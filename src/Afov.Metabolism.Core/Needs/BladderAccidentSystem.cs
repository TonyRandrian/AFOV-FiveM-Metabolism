using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Needs;

public sealed class BladderAccidentSystem : ISimulationSystem
{
    private const float HygieneLoss = 80f;

    private readonly string _bladderGaugeId;
    private readonly string _hygieneGaugeId;

    public SimulationPhase Phase => SimulationPhase.Consequences;


    public BladderAccidentSystem(string bladderGaugeId, string hygieneGaugeId)
    {
        _bladderGaugeId = Guard.NotBlank(bladderGaugeId, nameof(bladderGaugeId));
        _hygieneGaugeId = Guard.NotBlank(hygieneGaugeId, nameof(hygieneGaugeId));
    }

    public void Update(CharacterState state, TickContext context)
    {
        Gauge bladder = state.Gauges.Get(_bladderGaugeId);

        if (bladder.State != GaugeState.Depleted)
            return;

        if (!bladder.IsFull)
            return;

        bladder.SetValue(bladder.Definition.Min);
        state.Gauges.Get(_hygieneGaugeId).Decrease(HygieneLoss);
        state.Effects.BladderAccident = true;
    }
}
