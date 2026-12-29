using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Client.Nui;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class EffectsListener
{
    private readonly ShiverActuator _shiver;
    private readonly ScreenBlurActuator _screenBlur;
    private readonly MovementSpeedActuator _movementSpeed;
    private readonly ControlRestrictionActuator _controls;
    private readonly NuiBridge _nui;


    public EffectsListener(
        ShiverActuator shiver,
        ScreenBlurActuator screenBlur,
        MovementSpeedActuator movementSpeed,
        ControlRestrictionActuator controls,
        NuiBridge nui)
    {
        _shiver = shiver ?? throw new ArgumentNullException(nameof(shiver));
        _screenBlur = screenBlur ?? throw new ArgumentNullException(nameof(screenBlur));
        _movementSpeed = movementSpeed ?? throw new ArgumentNullException(nameof(movementSpeed));
        _controls = controls ?? throw new ArgumentNullException(nameof(controls));
        _nui = nui ?? throw new ArgumentNullException(nameof(nui));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.EffectsUpdated] += new Action<float, float, float, float>
            (OnEffectsUpdated);
        eventHandlers[SyncEvents.RestrictionsUpdated] += new Action<List<object>>(OnRestrictionsUpdated);
    }

    private void OnEffectsUpdated(
        float shiver, 
        float blur, 
        float speedMultiplier, 
        float drowsiness)
    {
        _shiver.SetIntensity(shiver);
        _screenBlur.SetIntensity(blur);
        _movementSpeed.SetMultiplier(speedMultiplier);
        _nui.Send(NuiMessageTypes.DrowsinessUpdated, drowsiness.ToString(CultureInfo.InvariantCulture));
    }

    private void OnRestrictionsUpdated(List<object> restrictions)
    {
        _controls.SetRestrictions(restrictions.Select(restriction => restriction?.ToString() ?? string.Empty));
    }
}
