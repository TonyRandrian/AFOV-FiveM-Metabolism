using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class AnimationsListener
{
    private readonly WalkStyleActuator _walkStyle;
    private readonly BodyAnimationActuator _animation;


    public AnimationsListener(WalkStyleActuator walkStyle, BodyAnimationActuator animation)
    {
        _walkStyle = walkStyle ?? throw new ArgumentNullException(nameof(walkStyle));
        _animation = animation ?? throw new ArgumentNullException(nameof(animation));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.AnimationsUpdated] += new Action<string, List<object>, bool, bool, float>(OnAnimationsUpdated);
    }

    private void OnAnimationsUpdated(string walkStyle, List<object> clips, bool loopLastClip, bool canMove, float intervalSeconds)
    {
        _walkStyle.SetWalkStyle(walkStyle);
        _animation.SetAnimation(clips.Cast<string>(), loopLastClip, canMove, intervalSeconds);
    }
}
