namespace Afov.Metabolism.Client.Actuators;

using System;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Animations;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

internal sealed class PeriodicAnimationActuator
{
    private const int IntervalMilliseconds = 500;
    private const int FullBody = 0;

    private string _dictionary = string.Empty;
    private string _clip = string.Empty;
    private int _intervalMilliseconds;
    private int _nextPlayTime;
    private bool _isPlaying;


    public void SetAnimation(string dictionary, string clip, float intervalSeconds)
    {
        if (dictionary == _dictionary && clip == _clip)
            return;

        Stop(PlayerPedId());

        _dictionary = dictionary ?? string.Empty;
        _clip = clip ?? string.Empty;
        _intervalMilliseconds = (int)(Math.Max(1f, intervalSeconds) * 1000);
        _nextPlayTime = 0;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = PlayerPedId();

        if (_dictionary.Length == 0 
            || GetGameTimer() < _nextPlayTime 
            || !AnimationPlayer.IsSafeToPlay(ped))
            return;

        string dictionary = _dictionary;
        string clip = _clip;

        if (!await AnimationPlayer.LoadDictionaryAsync(dictionary))
            return;

        if (dictionary != _dictionary)
            return;

        TaskPlayAnim(ped, dictionary, clip, 8f, -8f, 1, FullBody, 0f, false, false, false);
        _isPlaying = true;
        _nextPlayTime = GetGameTimer() + _intervalMilliseconds;
    }

    private void Stop(int ped)
    {
        if (!_isPlaying)
            return;

        StopAnimTask(ped, _dictionary, _clip, 8f);
        _isPlaying = false;
    }
}
