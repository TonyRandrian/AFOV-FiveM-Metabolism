using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ScreenBlurActuator
{
    private const int IdleIntervalMilliseconds = 250;
    private const string TimecycleModifier = "hud_def_blur";
    private const float SmoothingPerFrame = 0.05f;
    private const float Epsilon = 0.01f;

    private float _target;
    private float _current;
    private bool _isActive;


    public void SetIntensity(float intensity)
    {
        _target = intensity;
    }

    public async Task OnTickAsync()
    {
        if (_target <= 0f && !_isActive)
        {
            await BaseScript.Delay(IdleIntervalMilliseconds);
            return;
        }

        _current += (_target - _current) * SmoothingPerFrame;

        if (_target <= 0f && _current < Epsilon)
        {
            Stop();
            return;
        }

        if (!_isActive)
        {
            SetTimecycleModifier(TimecycleModifier);
            _isActive = true;
        }

        SetTimecycleModifierStrength(_current);
    }

    private void Stop()
    {
        ClearTimecycleModifier();
        _current = 0f;
        _isActive = false;
    }
}
