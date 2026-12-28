using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Simulation;

namespace Afov.Metabolism.Core.Modifiers;

public sealed class GaugeChangesSystem : ISimulationSystem
{
    public SimulationPhase Phase => SimulationPhase.Variation;


    public void Update(CharacterState state, TickContext context)
    {
        state.GaugeChanges.Advance(context.DeltaSeconds);
    }
}
