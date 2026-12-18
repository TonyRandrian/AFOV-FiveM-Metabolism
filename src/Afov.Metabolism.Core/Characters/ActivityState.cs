using System;
using System.Collections.Generic;

namespace Afov.Metabolism.Core.Characters;

public sealed class ActivityState
{
    private readonly Dictionary<string, float> _restSeconds = [with(StringComparer.OrdinalIgnoreCase)];

    public PlayerActivity Current { get; private set; }


    public void Set(PlayerActivity activity)
    {
        Current = activity;
    }

    public bool IsActive(PlayerActivity activity)
    {
        return (Current & activity) != 0;
    }

    public void ResetRest(string gaugeId)
    {
        _restSeconds[gaugeId] = 0f;
    }

    public float AddRest(string gaugeId, float seconds)
    {
        _restSeconds.TryGetValue(gaugeId, out float rest);
        rest += seconds;
        _restSeconds[gaugeId] = rest;

        return rest;
    }
}
