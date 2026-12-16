using System;
using System.Threading.Tasks;

using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Server.Api.Events;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Server.Bootstrap;

internal sealed class SimulationTicker
{
    private const int IntervalMilliseconds = 1000;

    private readonly SimulationRunner _runner;
    private readonly GaugesSubscriptions _gaugesSubscriptions;
    private long _lastTickTime;


    public SimulationTicker(SimulationRunner runner, GaugesSubscriptions gaugesSubscriptions)
    {
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _gaugesSubscriptions = gaugesSubscriptions ?? throw new ArgumentNullException(nameof(gaugesSubscriptions));
        _lastTickTime = API.GetGameTimer();
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        float elapsedSeconds = Math.Max(0L, now - _lastTickTime) / 1000f;
        _lastTickTime = now;

        _runner.Tick(new TickContext(elapsedSeconds));
        _gaugesSubscriptions.PublishAll();
    }
}