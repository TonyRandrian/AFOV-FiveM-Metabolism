using System;
using System.Threading.Tasks;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ScreenBlurActuator
{
    private const string TimecycleModifier = "hud_def_blur";
    private const float SmoothingPerFrame = 0.05f;
    private const float Epsilon = 0.01f;

    private float _target;
    private float _current;
    private bool _isActive;


    public void SetIntensity(float intensity)
    {
        _target = Math.Max(0f, Math.Min(1f, intensity));
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(0);

        _current += (_target - _current) * SmoothingPerFrame;

        if (_target <= 0f && _current < Epsilon)
        {
            Stop();
            return;
        }

        if (!_isActive)
        {
            API.SetTimecycleModifier(TimecycleModifier);
            _isActive = true;
        }

        API.SetTimecycleModifierStrength(_current);
    }

    private void Stop()
    {
        _current = 0f;

        if (!_isActive)
            return;

        API.ClearTimecycleModifier();
        _isActive = false;
    }
}
