namespace Afov.Metabolism.Client.Animations;

using System.Threading.Tasks;

using static CitizenFX.Core.Native.API;

internal sealed class AnimationClip
{
    public const int PlayOnce = 0;
    public const int Loop = 1;
    public const int HoldLastFrame = 2;
    public const int NotInterruptible = 8;
    public const int OverPlayerActions = 32;

    private const char PathSeparator = '/';
    private const int AnyTask = 3;
    private const float NormalBlend = 8f;
    private const float SmoothBlend = 2f;

    private readonly string _dictionary;
    private readonly string _name;

    public string Path { get; }
    public int DurationMilliseconds => (int)(GetAnimDuration(_dictionary, _name) * 1000f);


    public AnimationClip(string path)
    {
        int separator = path.IndexOf(PathSeparator);

        Path = path;
        _dictionary = path.Substring(0, separator);
        _name = path.Substring(separator + 1);
    }

    public Task<bool> LoadAsync()
    {
        return AnimationPlayer.LoadDictionaryAsync(_dictionary);
    }

    public bool IsPlaying(int ped)
    {
        return IsEntityPlayingAnim(ped, _dictionary, _name, AnyTask);
    }

    public void Play(int ped, int playback)
    {
        float blendIn = (playback & Loop) != 0 ? SmoothBlend : NormalBlend;
        TaskPlayAnim(
            ped, 
            _dictionary, 
            _name, 
            blendIn, 
            -NormalBlend, 
            -1,
            playback,
            0f,
            false,
            false,
            false);
    }

    public void Stop(int ped)
    {
        StopAnimTask(ped, _dictionary, _name, NormalBlend);
    }
}
