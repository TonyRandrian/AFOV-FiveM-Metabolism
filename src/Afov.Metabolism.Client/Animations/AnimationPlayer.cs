using System;
using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Animations;

internal static class AnimationPlayer
{
    private const int LoadAttempts = 100;
    private const int LoadAttemptDelayMilliseconds = 10;


    public static async Task<bool> LoadDictionaryAsync(string dictionary)
    {
        RequestAnimDict(dictionary);

        for (int attempt = 0; attempt < LoadAttempts && !HasAnimDictLoaded(dictionary); attempt++)
            await BaseScript.Delay(LoadAttemptDelayMilliseconds);

        if (HasAnimDictLoaded(dictionary))
            return true;

        Debug.WriteLine($"[Metabolism] Animation dictionary not loaded: {dictionary}");
        return false;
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
