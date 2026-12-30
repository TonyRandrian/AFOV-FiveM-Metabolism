using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Animations;

/// Plays animations on the character of this player
internal static class AnimationPlayer
{

    /// The dictionary and the clip are enough. False if the clip could not be played.
    public static Task<bool> PlayAsync(
        string dictionary,
        string name,
        AnimationOptions options = AnimationOptions.PlayOnce,
        float blendIn = AnimationClip.NormalBlend,
        float blendOut = AnimationClip.NormalBlend)
    {
        return PlayAsync(new AnimationClip(dictionary, name), options, blendIn, blendOut);
    }

    public static async Task<bool> PlayAsync(
        AnimationClip clip,
        AnimationOptions options = AnimationOptions.PlayOnce,
        float blendIn = AnimationClip.NormalBlend,
        float blendOut = AnimationClip.NormalBlend)
    {
        if (!await clip.LoadAsync())
            return false;

        int ped = PlayerPedId();

        if (!IsSafeToPlay(ped))
            return false;

        clip.Play(ped, options, blendIn, blendOut);
        return true;
    }

    /// Same as PlayAsync, but waits for the end of the clip
    public static async Task<bool> PlayToEndAsync(AnimationClip clip)
    {
        if (!await PlayAsync(clip))
            return false;

        await BaseScript.Delay(clip.DurationMilliseconds);
        return true;
    }

    public static async Task<bool> LoadAllAsync(IEnumerable<AnimationClip> clips)
    {
        foreach (AnimationClip clip in clips)
        {
            if (!await clip.LoadAsync())
                return false;
        }

        return true;
    }

    public static bool IsSafeToPlay(int ped)
    {
        return CanLieDown(ped)
            && !IsPedGettingUp(ped)
            && !IsPlayerFreeAiming(PlayerId());
    }

    internal static bool CanLieDown(int ped)
    {
        return !IsPedInAnyVehicle(ped, false)
            && !IsPedFalling(ped)
            && !IsPedRagdoll(ped)
            && !IsPedClimbing(ped)
            && !IsPedSwimming(ped)
            && !IsEntityDead(ped);
    }
}
