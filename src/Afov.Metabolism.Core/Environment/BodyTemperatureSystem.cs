using System;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Environment;

public sealed class BodyTemperatureSystem : ISimulationSystem
{
    private readonly BodyTemperatureSettings _settings;
    public SimulationPhase Phase => SimulationPhase.Variation;


    public BodyTemperatureSystem(BodyTemperatureSettings settings)
    {
        _settings = Guard.NotNull(settings, nameof(settings));
    }

    public void Update(CharacterState state, TickContext context)
    {
        if (context.AmbientCelsius is not float ambient)
            return;

        Gauge body = state.Gauges.Get(_settings.GaugeId);
        float target = TargetFor(ambient, state.ClothingCelsius);
        float ratio = 1f - (float)Math.Exp(-context.DeltaSeconds / _settings.ResponseSeconds);

        body.SetValue(body.Value + (target - body.Value) * ratio);
    }

    public float TargetFor(float ambientCelsius, float clothingCelsius)
    {
        float feltInCold = ambientCelsius + clothingCelsius;
        float feltInHeat = ambientCelsius + clothingCelsius * _settings.ClothingHeatShare;

        if (feltInCold < _settings.ComfortMinCelsius)
            return _settings.NormalCelsius - (_settings.ComfortMinCelsius - feltInCold) * _settings.ColdSensitivity;

        if (feltInHeat > _settings.ComfortMaxCelsius)
            return _settings.NormalCelsius + (feltInHeat - _settings.ComfortMaxCelsius) * _settings.HeatSensitivity;

        return _settings.NormalCelsius;
    }
}
