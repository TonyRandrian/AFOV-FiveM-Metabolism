using System.Threading.Tasks;

using Afov.Metabolism.Client.Animations;

using static CitizenFX.Core.Native.API;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ShiverActuator
{
    private const int IntervalMilliseconds = 200;
    private const string CameraShake = "ROAD_VIBRATION_SHAKE";
    private const float MaxShakeAmplitude = 0.6f;
    private const int AnimationIntervalMilliseconds = 15000;
    private const AnimationOptions WhileMoving = AnimationOptions.UpperBodyOnly | AnimationOptions.OverPlayerActions;

    private static readonly AnimationClip Shivering = new("amb@world_human_bum_standing@twitchy@idle_a", "idle_a");

    private float _intensity;
    private bool _isShaking;
    private bool _isAnimating;
    private int _nextAnimationTime;


    public void SetIntensity(float intensity)
    {
        _intensity = intensity;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = PlayerPedId();

        if (_intensity <= 0f || IsEntityDead(ped))
        {
            Stop(ped);
            return;
        }

        Shake();
        await AnimateAsync(ped);
    }

    private void Shake()
    {
        float amplitude = _intensity * MaxShakeAmplitude;

        if (!_isShaking || !IsGameplayCamShaking())
        {
            ShakeGameplayCam(CameraShake, amplitude);
            _isShaking = true;
        }

        SetGameplayCamShakeAmplitude(amplitude);
    }

    private async Task AnimateAsync(int ped)
    {
        if (GetGameTimer() < _nextAnimationTime || !AnimationPlayer.IsSafeToPlay(ped))
            return;

        _nextAnimationTime = GetGameTimer() + AnimationIntervalMilliseconds;

        if (await AnimationPlayer.PlayAsync(Shivering, WhileMoving,
            AnimationClip.SmoothBlend, AnimationClip.SmoothBlend))
            _isAnimating = true;
    }

    private void Stop(int ped)
    {
        if (_isShaking)
        {
            StopGameplayCamShaking(true);
            _isShaking = false;
        }

        if (_isAnimating)
        {
            Shivering.Stop(ped, AnimationClip.SmoothBlend);
            _isAnimating = false;
        }

        _nextAnimationTime = 0;
    }
}
