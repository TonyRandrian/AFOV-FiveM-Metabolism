using System.Threading.Tasks;

using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Sensors;

internal sealed class ActivitySensor
{
    private const int IntervalMilliseconds = 100;
    private const float UnlimitedUnderwaterSeconds = 999999f;

    private bool _hasSent;
    private bool _wasSprinting;
    private bool _wasUnderwater;


    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = PlayerPedId();
        DisableNativeBreathAndStamina(ped);

        bool isSprinting = IsPedSprinting(ped);
        bool isUnderwater = IsPedSwimmingUnderWater(ped);

        if (_hasSent
            && isSprinting == _wasSprinting
            && isUnderwater == _wasUnderwater)
            return;

        _hasSent = true;
        _wasSprinting = isSprinting;
        _wasUnderwater = isUnderwater;
        BaseScript.TriggerServerEvent(SyncEvents.ActivityChanged, isSprinting, isUnderwater);
    }

    private static void DisableNativeBreathAndStamina(int ped)
    {
        RestorePlayerStamina(PlayerId(), 1f);
        SetPedMaxTimeUnderwater(ped, UnlimitedUnderwaterSeconds);
    }
}
