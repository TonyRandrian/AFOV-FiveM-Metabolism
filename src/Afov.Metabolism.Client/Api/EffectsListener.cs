using System;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class EffectsListener
{
    private readonly ShiverActuator _shiver;
    private readonly ScreenBlurActuator _screenBlur;
    private readonly MovementSpeedActuator _movementSpeed;


    public EffectsListener(
        ShiverActuator shiver,
        ScreenBlurActuator screenBlur,
        MovementSpeedActuator movementSpeed)
    {
        _shiver = shiver ?? throw new ArgumentNullException(nameof(shiver));
        _screenBlur = screenBlur ?? throw new ArgumentNullException(nameof(screenBlur));
        _movementSpeed = movementSpeed ?? throw new ArgumentNullException(nameof(movementSpeed));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.EffectsUpdated] += new Action<float, float, float>
            (OnEffectsUpdated);
    }

    private void OnEffectsUpdated(float shiver, float blur, float speedMultiplier)
    {
        _shiver.SetIntensity(shiver);
        _screenBlur.SetIntensity(blur);
        _movementSpeed.SetMultiplier(speedMultiplier);
    }
}
