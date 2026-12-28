using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Modifiers;

public sealed class GaugeChanges
{
    private readonly List<GaugeChange> _active = [];

    public IReadOnlyList<GaugeChange> Active => _active;


    public void Start(GaugeChange change)
    {
        Guard.NotNull(change, nameof(change));

        _active.RemoveAll(active => HasId(active, change.Id) && active.Gauge == change.Gauge);
        _active.Add(change);
    }

    public void Stop(string id)
    {
        Guard.NotBlank(id, nameof(id));

        _active.RemoveAll(active => HasId(active, id));
    }

    public void StopEndless()
    {
        _active.RemoveAll(active => active.IsEndless);
    }

    public void Clear()
    {
        _active.Clear();
    }

    public void Advance(float deltaSeconds)
    {
        foreach (GaugeChange change in _active)
            change.Advance(deltaSeconds);

        _active.RemoveAll(change => change.IsOver);
    }

    private static bool HasId(GaugeChange change, string id)
    {
        return string.Equals(change.Id, id, StringComparison.OrdinalIgnoreCase);
    }
}
