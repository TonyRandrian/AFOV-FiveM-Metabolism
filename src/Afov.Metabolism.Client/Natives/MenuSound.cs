using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Natives;

internal static class MenuSound
{
    private const string SoundSet = "HUD_FRONTEND_DEFAULT_SOUNDSET";
    private const int NoSoundId = -1;


    public static void Play(string name)
    {
        PlaySoundFrontend(NoSoundId, name, SoundSet, true);
    }
}
