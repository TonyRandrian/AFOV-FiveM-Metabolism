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
    private const int NoPed = 0;

    private AnimationClip[] _clips = [];
    private bool _loopLastClip;
    private int _repeatMilliseconds;
    private int _nextClip;
    private int _nextPlayTime;
    private int _pausedUntil;
    private int _groundedPed = NoPed;

    public bool IsOnGround => _groundedPed != NoPed;


    public void SetAnimation(IEnumerable<string> clipPaths, bool loopLastClip, float intervalSeconds)
    {
        AnimationClip[] clips = [.. clipPaths.Select(path => new AnimationClip(path))];
        bool hasSameClips = HasSameClips(clips);
        bool staysOnGround = IsOnGround && loopLastClip;

        _loopLastClip = loopLastClip;
        _repeatMilliseconds = (int)(intervalSeconds * 1000f);

        if (HasSameClips(clips))
            return;

        if (!staysOnGround)
        {
            Stop(PlayerPedId());
            LeaveGround();
        }

        _clips = clips;
        _nextClip = staysOnGround ? clips.Length - 1 : 0;
        _nextPlayTime = 0;
    }

    public void PauseFor(int milliseconds)
    {
        _pausedUntil = GetGameTimer() + milliseconds;
    }

    public void LeaveGround()
    {
        if (!IsOnGround)
            return;

        SetPedCanRagdoll(_groundedPed, true);
        _groundedPed = NoPed;
        _nextClip = 0;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = PlayerPedId();

        if (ped != _groundedPed || IsEntityDead(ped))
            LeaveGround();

        if (_clips.Length == 0)
            return;

        if (_loopLastClip && IsPedGettingUp(ped))
            SkipToLastClip();

        if (GetGameTimer() >= Math.Max(_nextPlayTime, _loopLastClip ? 0 : _pausedUntil)
            && AnimationPlayer.IsSafeToPlay(ped))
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

        if (_loopLastClip)
            KeepOnGround(ped);

        if (isLooped)
        {
            clip.Play(ped, AnimationClip.Loop | AnimationClip.NotInterruptible);
            return;
        }

        int playback = isLastClip ? AnimationClip.PlayOnce : AnimationClip.HoldLastFrame;
        clip.Play(ped, isLastClip ? playback | AnimationClip.NotInterruptible : playback);

        _nextClip = isLastClip ? 0 : _nextClip + 1;
        _nextPlayTime = GetGameTimer() + clip.DurationMilliseconds + (isLastClip ? _repeatMilliseconds : 0);
    }

    private void KeepOnGround(int ped)
    {
        SetPedCanRagdoll(ped, false);
        _groundedPed = ped;
    }

    private void SkipToLastClip()
    {
        _nextClip = _clips.Length - 1;
        _nextPlayTime = 0;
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
