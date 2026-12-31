using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Characters.Snapshot;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Modifiers;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Characters;

public sealed class CharacterFactory
{
    private readonly GaugeDefinition[] _gaugeDefinitions;
    private readonly string _healthGaugeId;


    public CharacterFactory(IEnumerable<GaugeDefinition> gaugeDefinitions, string healthGaugeId)
    {
        _gaugeDefinitions = [.. Guard.NotNull(gaugeDefinitions, nameof(gaugeDefinitions))];
        _healthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));
    }

    public CharacterState CreateNew()
    {
        return new CharacterState(GaugeSet.CreateNew(_gaugeDefinitions));
    }

    /// Starts from a new character, then applies what was saved
    /// A gauge added since then keeps its initial value,
    /// a gauge removed since then is ignored
    public CharacterState Restore(CharacterSnapshot snapshot)
    {
        Guard.NotNull(snapshot, nameof(snapshot));

        CharacterState state = CreateNew();

        foreach (KeyValuePair<string, float> saved in snapshot.GaugeValues)
            state.Gauges.Find(saved.Key)?.SetValue(saved.Value);

        foreach (GaugeChangeSnapshot saved in snapshot.GaugeChanges)
        {
            if (state.Gauges.Find(saved.GaugeId) is Gauge gauge)
                state.GaugeChanges.Start(new GaugeChange(
                    saved.Id,
                    gauge,
                    saved.AmountPerSecond,
                    saved.RemainingSeconds));
        }

        if (state.Gauges.Get(_healthGaugeId).State == GaugeState.Depleted)
            state.Die();

        return state;
    }
}
