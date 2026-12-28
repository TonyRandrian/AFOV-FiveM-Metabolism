using System;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Damage;
using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Environment;
using Afov.Metabolism.Core.Exertion;
using Afov.Metabolism.Core.Health;
using Afov.Metabolism.Core.Modifiers;
using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Server.Api.Commands;
using Afov.Metabolism.Server.Api.Events;
using Afov.Metabolism.Server.Configuration;
using Afov.Metabolism.Server.Configuration.Sources;
using Afov.Metabolism.Server.Integrations;
using Afov.Metabolism.Server.Logging;
using Afov.Metabolism.Server.Networking;
using Afov.Metabolism.Server.Persistence;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Server.Bootstrap;

public sealed class ServerMain : BaseScript
{
    private readonly CitizenFxLogger _logger = new();

    public ServerMain()
    {
        try
        {
            Start();
        }
        catch (Exception exception)
        {
            _logger.Error("Startup failed, metabolism is disabled.", exception);
        }
    }

    private void Start()
    {
        string resourceName = API.GetCurrentResourceName();
        IMetabolismConfigSource configSource = new JsonMetabolismConfigSource(path => API.LoadResourceFile(resourceName, path));
        MetabolismConfig config = configSource.Load();

        SimulationPipeline pipeline = new(
        [
            new NeedsSystem(config.NeedRates),
            new GaugeChangesSystem(),
            new ActivityGaugesSystem(config.ActivityGauges),
            new BodyTemperatureSystem(config.BodyTemperature),
            new GaugeInfluencesSystem(config.GaugeInfluences),
            new BladderAccidentSystem(MetabolismConfig.BladderGaugeId, MetabolismConfig.HygieneGaugeId),
            new DeathSystem(MetabolismConfig.HealthGaugeId),
            new GaugeEffectsSystem(config.BodyEffects),
            new GaugeAnimationsSystem(config.GaugeAnimations),
            new GaugeRestrictionsSystem(config.GaugeRestrictions)
        ]);

        ActiveCharacters characters = new(new InMemoryCharacterRepository(), new CharacterFactory(config.Gauges));
        SimulationRunner runner = new(characters, pipeline, _logger);

        PlayerConnectionEvents connections = new(characters, _logger);
        connections.Register(EventHandlers);
        connections.JoinAlreadyConnected(Players);

        InMemoryInventory inventory = new();
        ClientSubscriptions clientSubscriptions = new(characters, config.Consumables, inventory);
        clientSubscriptions.Register(EventHandlers);
        new ActivityEvents(characters).Register(EventHandlers);
        new LifeEvents(characters, MetabolismConfig.HealthGaugeId).Register(EventHandlers);

        BodyZoneMap zones = new(config.BodyZones);
        DamageApplier damage = new(config.DamageSources, zones, MetabolismConfig.HealthGaugeId);
        new DamageEvents(characters, damage).Register(EventHandlers);

        TreatmentApplier treatment = new(config.Consumables, zones, inventory, MetabolismConfig.HealthGaugeId);
        new TreatmentEvents(characters, treatment, clientSubscriptions).Register(EventHandlers);

        new PublicApiEvents(characters, Players, _logger).Register(EventHandlers);

        new GaugesDebugCommand(characters, Players).Register();
        new TreatmentDebugCommand(characters, Players, config.Consumables, inventory, treatment).Register();

        WeatherAmbientTemperature ambientTemperature = new(GlobalState);
        PlayerEquipment equipment = new(characters, Players, MetabolismConfig.LoadGaugeId);

        Tick += new SimulationTicker(runner, ambientTemperature, equipment, clientSubscriptions).OnTickAsync;

        _logger.Info($"Started with {config.Gauges.Count} gauges and {pipeline.Systems.Count} simulation systems.");
    }
}
