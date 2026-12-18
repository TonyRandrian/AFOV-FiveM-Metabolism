using System.Threading.Tasks;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class WalkStyleActuator
{
    private const int IntervalMilliseconds = 1000;
    private const int LoadAttempts = 100;
    private const int LoadAttemptDelayMilliseconds = 10;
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

        int ped = API.PlayerPedId();

        if (ped == _ped && _wanted == _applied)
            return;

        _ped = ped;

        if (_wanted.Length == 0)
        {
            API.ResetPedMovementClipset(ped, BlendSeconds);
            _applied = _wanted;
            return;
        }

        string walkStyle = _wanted;

        if (!await LoadAsync(walkStyle))
            return;

        API.SetPedMovementClipset(ped, walkStyle, BlendSeconds);
        _applied = walkStyle;
    }

    private async Task<bool> LoadAsync(string clipSet)
    {
        API.RequestClipSet(clipSet);

        for (int attempt = 0; attempt < LoadAttempts && !API.HasClipSetLoaded(clipSet); attempt++)
            await BaseScript.Delay(LoadAttemptDelayMilliseconds);

        return API.HasClipSetLoaded(clipSet);
    }
}
