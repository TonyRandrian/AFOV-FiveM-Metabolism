using System;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class AnimationsListener
{
    private readonly WalkStyleActuator _walkStyle;
    private readonly PeriodicAnimationActuator _animation;


    public AnimationsListener(WalkStyleActuator walkStyle, PeriodicAnimationActuator animation)
    {
        _walkStyle = walkStyle ?? throw new ArgumentNullException(nameof(walkStyle));
        _animation = animation ?? throw new ArgumentNullException(nameof(animation));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.AnimationsUpdated] += new Action<string, string, string, float>(OnAnimationsUpdated);
    }

    private void OnAnimationsUpdated(string walkStyle, string dictionary, string clip, float intervalSeconds)
    {
        _walkStyle.SetWalkStyle(walkStyle);
        _animation.SetAnimation(dictionary, clip, intervalSeconds);
    }
}
