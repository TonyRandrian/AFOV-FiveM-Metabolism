using System.Collections.Generic;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Characters.Snapshot;

public sealed class CharacterSnapshot
{
    public IReadOnlyDictionary<string, float> GaugeValues { get; }
    public IReadOnlyList<GaugeChangeSnapshot> GaugeChanges { get; }


    public CharacterSnapshot(
        IReadOnlyDictionary<string, float> gaugeValues,
        IReadOnlyList<GaugeChangeSnapshot> gaugeChanges)
    {
        GaugeValues = Guard.NotNull(gaugeValues, nameof(gaugeValues));
        GaugeChanges = Guard.NotNull(gaugeChanges, nameof(gaugeChanges));
    }
}
