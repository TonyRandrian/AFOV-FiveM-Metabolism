using System;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Animations;

using CitizenFX.Core;
using CitizenFX.Core.Native;
using CitizenFX.Core.NaturalMotion;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ShiverActuator
{
    private const int IntervalMilliseconds = 200;
    private const string CameraShake = "ROAD_VIBRATION_SHAKE";
    private const float MaxShakeAmplitude = 0.6f;
    private const string AnimationDictionary = "amb@world_human_bum_standing@twitchy@idle_a";
    private const string AnimationClip = "idle_a";
    private const int UpperBodyWhileMoving = 48;
    private const int AnimationIntervalMilliseconds = 15000;

    private float _intensity;
    private bool _isShaking;
    private bool _isAnimating;
    private int _nextAnimationTime;


    public void SetIntensity(float intensity)
    {
        _intensity = Math.Max(0f, Math.Min(1f, intensity));
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = API.PlayerPedId();

        if (_intensity <= 0f || API.IsEntityDead(ped))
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

        if (!_isShaking || !API.IsGameplayCamShaking())
        {
            API.ShakeGameplayCam(CameraShake, amplitude);
            _isShaking = true;
        }

        API.SetGameplayCamShakeAmplitude(amplitude);
    }

    private async Task AnimateAsync(int ped)
    {
        if (API.GetGameTimer() < _nextAnimationTime || !AnimationPlayer.IsSafeToPlay(ped))
            return;

        _nextAnimationTime = API.GetGameTimer() + AnimationIntervalMilliseconds;

        if (!await AnimationPlayer.LoadDictionaryAsync(AnimationDictionary))
            return;

        if (_intensity <= 0f || API.IsEntityDead(ped))
            return;

        API.TaskPlayAnim(ped, AnimationDictionary, AnimationClip, 2f, -2f, -1,
            UpperBodyWhileMoving, 0f, false, false, false);
        _isAnimating = true;
    }

    private void Stop(int ped)
    {
        if (_isShaking)
        {
            API.StopGameplayCamShaking(true);
            _isShaking = false;
        }

        if (_isAnimating)
        {
            API.StopAnimTask(ped, AnimationDictionary, AnimationClip, 2f);
            _isAnimating = false;
        }

        _nextAnimationTime = 0;
    }
}
