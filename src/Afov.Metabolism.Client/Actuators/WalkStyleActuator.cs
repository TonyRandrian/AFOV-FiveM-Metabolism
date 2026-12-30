using System.Threading.Tasks;

using Afov.Metabolism.Client.Natives;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class WalkStyleActuator
{
    private const int IntervalMilliseconds = 1000;
    private const float BlendSeconds = 1f;

    private string _wanted = string.Empty;
    private string _applied = string.Empty;
    private int _ped;


    public void SetWalkStyle(string walkStyle)
    {
        _wanted = walkStyle ?? string.Empty;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = PlayerPedId();

        if (ped == _ped && _wanted == _applied)
            return;

        string walkStyle = _wanted;

        if (walkStyle.Length == 0)
            ResetPedMovementClipset(ped, BlendSeconds);
        else if (await AssetLoader.LoadWalkStyleAsync(walkStyle))
            SetPedMovementClipset(ped, walkStyle, BlendSeconds);
        else
            return;

        _ped = ped;
        _applied = walkStyle;
    }
}
