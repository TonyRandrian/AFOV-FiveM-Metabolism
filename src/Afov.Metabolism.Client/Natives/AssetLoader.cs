using System;
using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Natives;

internal static class AssetLoader
{
    private const int LoadAttempts = 100;
    private const int LoadAttemptsDelayMilliseconds = 10;


    public static Task<bool> LoadAnimationsAsync(string dictionary)
    {
        return LoadAsync(dictionary, RequestAnimDict, HasAnimDictLoaded);
    }

    public static Task<bool> LoadWalkStyleAsync(string clipSet)
    {
        return LoadAsync(clipSet, RequestClipSet, HasClipSetLoaded);
    }

    public static Task<bool> LoadParticlesAsync(string asset)
    {
        return LoadAsync(asset, RequestNamedPtfxAsset, HasNamedPtfxAssetLoaded);
    }

    private static async Task<bool> LoadAsync(
        string name,
        Action<string> request,
        Func<string, bool> isLoaded)
    {
        request(name);

        for (int attempt = 0; attempt < LoadAttempts && !isLoaded(name); attempt++)
            await BaseScript.Delay(LoadAttemptsDelayMilliseconds);

        if (isLoaded(name))
            return true;

        Debug.WriteLine($"[Metabolism] Asset not loaded: {name}");
        return false;
    }
}
