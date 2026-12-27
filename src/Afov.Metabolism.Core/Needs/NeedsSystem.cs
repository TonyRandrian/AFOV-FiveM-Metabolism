using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Simulation;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Needs;

public sealed class NeedsSystem : ISimulationSystem
{
    private readonly NeedDrainRate[] _rates;

    public SimulationPhase Phase => SimulationPhase.Variation;


    public NeedsSystem(IEnumerable<NeedDrainRate> rates)
    {
        Guard.NotNull(rates, nameof(rates));

        HashSet<string> seenGaugeIds = [with(StringComparer.OrdinalIgnoreCase)];
        List<NeedDrainRate> ordered = [];

        foreach (NeedDrainRate rate in rates)
        {
            Guard.NotNull(rate, nameof(rates));

            if (!seenGaugeIds.Add(rate.GaugeId))
                throw new ArgumentException($"Duplicate need for gauge '{rate.GaugeId}'.", nameof(rates));

            ordered.Add(rate);
        }

        _rates = [.. ordered];
    }

    public void Update(CharacterState state, TickContext context)
    {
        for (int i = 0; i < _rates.Length; i++)
        {
            NeedDrainRate rate = _rates[i];
            Gauge gauge = state.Gauges.Get(rate.GaugeId);
            float amount = rate.DrainPerSecond * context.DeltaSeconds;

            if (gauge.Definition.FillsUp)
                gauge.Increase(amount);
            else
                gauge.Decrease(amount);
        }
    }
}
