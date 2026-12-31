using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Damage;
using Afov.Metabolism.Core.Effects;
using Afov.Metabolism.Core.Environment;
using Afov.Metabolism.Core.Exertion;
using Afov.Metabolism.Core.Health;
using Afov.Metabolism.Core.Modifiers;
using Afov.Metabolism.Core.Needs;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Core.Vitals;
using Afov.Metabolism.Server.Api.Commands;
using Afov.Metabolism.Server.Api.Controllers;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Configuration;
using Afov.Metabolism.Server.Configuration.Sources;
using Afov.Metabolism.Server.Integrations;
using Afov.Metabolism.Server.Logging;
using Afov.Metabolism.Server.Persistence;

using CitizenFX.Core;
using CitizenFX.Core.Native;

using Npgsql;

namespace Afov.Metabolism.Server.Bootstrap;

public sealed class ServerMain : BaseScript
{
    private const string DatabaseConvar = "afov_metabolism_database";
    private static readonly TimeSpan DatabaseStopTimeout = TimeSpan.FromSeconds(5);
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

        DatabaseThread database = StartDatabaseThread(resourceName);
        ICharacterRepository repository = CreateRepository(database, config.Gauges);
        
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

        ActiveCharacters characters = new();
        CharacterFactory factory = new(config.Gauges, MetabolismConfig.HealthGaugeId);
        CharacterPersistence persistence = new(characters, factory, repository, database);
        SimulationRunner runner = new(characters, pipeline, _logger);

        InMemoryInventory inventory = new();
        BodyZoneMap zones = new(config.BodyZones);
        DamageApplier damage = new(config.DamageSources, zones, MetabolismConfig.HealthGaugeId);
        TreatmentApplier treatment = new(config.Consumables, zones, inventory, MetabolismConfig.HealthGaugeId);
        ClientSubscriptions clientSubscriptions = new(characters, config.Consumables, inventory);

        PlayerEquipment equipment = new(characters, Players, MetabolismConfig.LoadGaugeId);
        equipment.Listen();

        ConnectionController connection = new(persistence, clientSubscriptions, equipment, _logger);
        connection.JoinAlreadyConnected(Players);

        connection.Register(EventHandlers);
        new ActivityController(characters).Register(EventHandlers);
        new DamageController(characters, damage).Register(EventHandlers);
        new GroundShotController(characters).Register(EventHandlers);
        new LifeController(characters, equipment, MetabolismConfig.HealthGaugeId).Register(EventHandlers);
        new TreatmentController(characters, treatment, clientSubscriptions).Register(EventHandlers);
        new PublicApiController(characters, Players, _logger).Register(EventHandlers);

        new GaugesDebugCommand(characters, Players).Register();
        new TreatmentDebugCommand(characters, Players, config.Consumables, inventory, treatment).Register();

        WeatherAmbientTemperature ambientTemperature = new(GlobalState);

        Tick += new SimulationTicker(runner, ambientTemperature, clientSubscriptions).OnTickAsync;

        _logger.Info($"Started with {config.Gauges.Count} gauges and {pipeline.Systems.Count} simulation systems.");
    }

    /// PostgreSQL when its address is set, the memory otherwise
    private ICharacterRepository CreateRepository(DatabaseThread database, IReadOnlyList<GaugeDefinition> gauges)
    {
        string connectionString = API.GetConvar(DatabaseConvar, string.Empty);

        if (connectionString.Length == 0)
        {
            _logger.Warning($"No database: {DatabaseConvar} is not set, characters are kept in memory only");
            return new InMemoryCharacterRepository();
        }

        NpgsqlDataSource dataSource = NpgsqlDataSource.Create(connectionString);
        DatabaseMigrator migrator = new(dataSource);
        GaugeTable gaugeTable = new(dataSource, gauges);

        database.Send(migrator.Migrate, scripts => _logger.Info($"Database ready, {scripts.Count} new script(s) applied"));
        database.Send(gaugeTable.FindDifferences, differences =>
        {
            foreach (string difference in differences)
                _logger.Error(difference);
        });

        return new PostgresCharacterRepository(dataSource);
    }

    private DatabaseThread StartDatabaseThread(string resourceName)
    {
        DatabaseThread database = new(_logger);

        Tick += database.OnTickAsync;
        EventHandlers["onResourceStop"] += new Action<string>(stoppedResource =>
        {
            if (stoppedResource == resourceName)
                database.Stop(DatabaseStopTimeout);
        });

        return database;
    }
}
