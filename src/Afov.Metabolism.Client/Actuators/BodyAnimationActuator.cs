using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Animations;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class BodyAnimationActuator
{
    private const int IntervalMilliseconds = 100;

    private AnimationClip[] _clips = [];
    private bool _loopLastClip;
    private int _repeatMilliseconds;
    private int _nextClip;
    private int _nextPlayTime;
    private int _pausedUntil;

    public void SetAnimation(IEnumerable<string> clipPaths, bool loopLastClip, float intervalSeconds)
    {
        _loopLastClip = loopLastClip;
        _repeatMilliseconds = (int)(intervalSeconds * 1000f);

        AnimationClip[] clips = [.. clipPaths.Select(path => new AnimationClip(path))];

        if (HasSameClips(clips))
            return;

        Stop(PlayerPedId());

        _clips = clips;
        _nextClip = 0;
        _nextPlayTime = 0;
    }

    public void PauseFor(int milliseconds)
    {
        _pausedUntil = GetGameTimer() + milliseconds;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        if (_clips.Length == 0 || GetGameTimer() < Math.Max(_nextPlayTime, _pausedUntil))
            return;

        int ped = PlayerPedId();

        if (AnimationPlayer.IsSafeToPlay(ped))
            await PlayNextClipAsync(ped);
    }

    private async Task PlayNextClipAsync(int ped)
    {
        AnimationClip[] clips = _clips;
        AnimationClip clip = clips[_nextClip];

        bool isLastClip = _nextClip == clips.Length - 1;
        bool isLooped = isLastClip && _loopLastClip;

        if (isLooped && clip.IsPlaying(ped))
            return;

        if (!await clip.LoadAsync() || clips != _clips)
            return;

        if (isLooped)
        {
            clip.Play(ped, AnimationClip.Loop);
            return;
        }

        clip.Play(ped, isLastClip ? AnimationClip.PlayOnce : AnimationClip.HoldLastFrame);

        _nextClip = isLastClip ? 0 : _nextClip + 1;
        _nextPlayTime = GetGameTimer() + clip.DurationMilliseconds + (isLastClip ? _repeatMilliseconds : 0);
    }

    private bool HasSameClips(AnimationClip[] clips)
    {
        return clips.Select(clip => clip.Path).SequenceEqual(_clips.Select(clip => clip.Path));
    }

    private void Stop(int ped)
    {
        foreach (AnimationClip clip in _clips)
            clip.Stop(ped);
    }
}
