using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Animations;
using Afov.Metabolism.Client.Natives;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class BodyAnimationActuator
{
    private const int IntervalMilliseconds = 100;
    private const int NoPed = 0;
    private const int FallBeforeGettingUpMilliseconds = 500;
    private const int LayerChangeMilliseconds = 200;

    private AnimationClip[] _clips = [];
    private bool _loopLastClip;
    private bool _canMove;
    private int _repeatMilliseconds;
    private int _nextClip;
    private int _nextPlayTime;
    private int _pausedUntil;
    private int _groundedPed = NoPed;

    public bool IsOnGround => _groundedPed != NoPed;
    /// A looped animation puts the character on the ground, except when the player can move
    private bool LiesDown => _loopLastClip && !_canMove;


    public void SetAnimation(
        IEnumerable<string> clipPaths,
        bool loopLastClip,
        bool canMove,
        float intervalSeconds)
    {
        AnimationClip[] clips = [.. clipPaths.Select(AnimationClip.Parse)];

        _loopLastClip = loopLastClip;
        _canMove = canMove;
        _repeatMilliseconds = (int)(intervalSeconds * 1000f);

        if (HasSameClips(clips))
            return;

        bool staysOnGround = IsOnGround && LiesDown;

        if (!staysOnGround)
        {
            if (IsOnGround)
                _ = GetUpAsync();
            else
                Stop(PlayerPedId(), _clips);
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

        if (IsOnGround && (ped != _groundedPed || !AnimationPlayer.CanLieDown(ped)))
        {
            Stop(ped, _clips);
            LeaveGround();
        }

        if (_clips.Length == 0)
            return;

        if (LiesDown && IsPedGettingUp(ped))
            SkipToLastClip();

        bool canPlay = CanPlay(ped);

        /// This animation stays above the others: 
        /// it must leave as soon as the body does something else
        if (_canMove && !canPlay)
            Stop(ped, _clips.Where(clip => clip.IsPlaying(ped)),
                AnimationClip.SmoothBlend);

        if (canPlay && GetGameTimer() >= _nextPlayTime)
            await PlayNextClipAsync(ped);
    }

    private bool CanPlay(int ped)
    {
        return LiesDown
            ? AnimationPlayer.CanLieDown(ped)
            : AnimationPlayer.IsSafeToPlay(ped) && GetGameTimer() >= _pausedUntil;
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

        if (LiesDown)
            KeepOnGround(ped);

        AnimationOptions options = isLooped ? AnimationOptions.Loop
            : isLastClip ? AnimationOptions.PlayOnce
            : AnimationOptions.HoldLastFrame;

        if (LiesDown)
            options |= AnimationOptions.NotInterruptible;

        if (_canMove)
            options |= AnimationOptions.WhileMoving;

        /// The loop plays over the fall, which stays underneath and hides the standing pose
        if (isLooped)
            options |= AnimationOptions.OverPlayerActions;

        clip.Play(
            ped,
            options,
            isLooped || _canMove ? AnimationClip.SmoothBlend : AnimationClip.NormalBlend);

        if (isLooped)
            return;

        _nextClip = isLastClip ? 0 : _nextClip + 1;
        _nextPlayTime = GetGameTimer() + clip.DurationMilliseconds + (isLastClip ? _repeatMilliseconds : 0);
    }

    private void KeepOnGround(int ped)
    {
        SetPedCanRagdoll(ped, false);
        _groundedPed = ped;
    }

    private async Task GetUpAsync()
    {
        int ped = _groundedPed;
        AnimationClip[] clips = _clips;
        AnimationClip loop = clips[clips.Length - 1];
        bool isLoopOnTop = loop.IsPlaying(ped);

        LeaveGround();
        PauseFor(LayerChangeMilliseconds * 2);

        // The fall underneath holds the body: free it while the loop still hides it
        if (isLoopOnTop)
        {
            Stop(ped, clips.Where(clip => clip != loop));
            await BaseScript.Delay(LayerChangeMilliseconds);
        }

        Peds.MakeFall(ped, FallBeforeGettingUpMilliseconds);

        // The loop leaves only once the body is limp, otherwise the character starts to stand up first
        if (isLoopOnTop)
            await BaseScript.Delay(LayerChangeMilliseconds);

        Stop(ped, clips);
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

    private static void Stop(
        int ped,
        IEnumerable<AnimationClip> clips,
        float blendOut = AnimationClip.NormalBlend)
    {
        foreach (AnimationClip clip in clips)
            clip.Stop(ped, blendOut);
    }
}
