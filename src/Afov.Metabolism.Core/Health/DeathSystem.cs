using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Health;

public sealed class DeathSystem : ISimulationSystem
{
    private readonly string _healthGaugeId;
    public SimulationPhase Phase => SimulationPhase.Death;


    public DeathSystem(string healthGaugeId)
    {
        _healthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));
    }

    public void Update(CharacterState state, TickContext context)
    {
        if (state.Gauges.Get(_healthGaugeId).State == GaugeState.Depleted)
            state.Die();
    }
}
