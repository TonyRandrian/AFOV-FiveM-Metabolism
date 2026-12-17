using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;

namespace Afov.Metabolism.Core.Environment;

public sealed class TemperatureEffectsSystem : ISimulationSystem
{
    private readonly string _temperatureGaugeId;
    private readonly TemperatureEffectsSettings _settings;

    public SimulationPhase Phase => throw new System.NotImplementedException();


    public TemperatureEffectsSystem(string temperatureGaugeId, TemperatureEffectsSettings settings)
    {
        _temperatureGaugeId = Guard.NotBlank(temperatureGaugeId, nameof(temperatureGaugeId));
        _settings = Guard.NotNull(settings, nameof(settings));
    }

    public void Update(CharacterState state, TickContext context)
    {
        float celsius = state.Gauges.Get(_temperatureGaugeId).Value;

        float extraThirst = _settings.Thirst.Resolve(celsius) * context.DeltaSeconds;
        state.Gauges.Get(_settings.ThirstGaugeId).Decrease(extraThirst);

        float damage = (_settings.ColdDamage.Resolve(celsius) +
            _settings.HeatDamage.Resolve(celsius)) * context.DeltaSeconds;
        state.Gauges.Get(_settings.HealthGaugeId).Decrease(damage);

        state.Effects.Set(
            _settings.Shiver.Resolve(celsius),
            _settings.Blur.Resolve(celsius),
            1f - _settings.Slowdown.Resolve(celsius));
    }
}
