namespace Afov.Metabolism.Client.Animations;

using System.Threading.Tasks;

using Afov.Metabolism.Client.Natives;

using static CitizenFX.Core.Native.API;

internal sealed class AnimationClip
{
    public const float NormalBlend = 8f;
    public const float SmoothBlend = 2f;

    private const char PathSeparator = '/';
    private const int AnyTask = 3;
    private const int UntilTheEnd = -1;
    private const float FromTheStart = 0f;

    private readonly string _dictionary;
    private readonly string _name;

    public string Path => $"{_dictionary}{PathSeparator}{_name}";
    public int DurationMilliseconds => (int)(GetAnimDuration(_dictionary, _name) * 1000f);


    public AnimationClip(string dictionary, string name)
    {
        _dictionary = dictionary;
        _name = name;
    }

    /// Reads a clip written "dictionary/clip", as in config/gauge-animations.json
    public static AnimationClip Parse(string path)
    {
        int separator = path.IndexOf(PathSeparator);

        return new AnimationClip(path.Substring(0, separator), path.Substring(separator + 1));
    }

    public Task<bool> LoadAsync()
    {
        return AssetLoader.LoadAnimationsAsync(_dictionary);
    }

    public bool IsPlaying(int ped)
    {
        return IsEntityPlayingAnim(ped, _dictionary, _name, AnyTask);
    }

    public void Play(
        int ped,
        AnimationOptions options = AnimationOptions.PlayOnce,
        float blendIn = NormalBlend,
        float blendOut = NormalBlend)
    {
        TaskPlayAnim(
            ped, _dictionary, _name,
            blendIn, -blendOut,
            UntilTheEnd, (int)options, FromTheStart,
            false, false, false);
    }

    public void Stop(int ped, float blendOut = NormalBlend)
    {
        StopAnimTask(ped, _dictionary, _name, blendOut);
    }
}
