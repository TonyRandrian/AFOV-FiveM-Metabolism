using System;
using System.Threading.Tasks;

using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Integrations;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Server.Bootstrap;

internal sealed class SimulationTicker
{
    private const int IntervalMilliseconds = 1000;

    private readonly SimulationRunner _runner;
    private readonly WeatherAmbientTemperature _ambientTemperature;
    private readonly PlayerEquipment _equipment;
    private readonly ClientSubscriptions _clientSubscriptions;
    private long _lastTickTime;


    public SimulationTicker(
        SimulationRunner runner,
        WeatherAmbientTemperature ambientTemperature,
        PlayerEquipment equipment,
        ClientSubscriptions gaugesSubscriptions)
    {
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _ambientTemperature = ambientTemperature ?? throw new ArgumentNullException(nameof(ambientTemperature));
        _equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        _clientSubscriptions = gaugesSubscriptions ?? throw new ArgumentNullException(nameof(gaugesSubscriptions));
        _lastTickTime = API.GetGameTimer();
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        float elapsedSeconds = Math.Max(0L, now - _lastTickTime) / 1000f;
        _lastTickTime = now;

        _equipment.ReadAll();

        _runner.Tick(new TickContext(elapsedSeconds, _ambientTemperature.ReadCelsius()));
        _clientSubscriptions.PublishAll();
    }
}