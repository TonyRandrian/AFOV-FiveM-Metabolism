using System;
using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class MovementSpeedActuator
{
    private const int IdleIntervalMilliseconds = 250;
    private const float NormalSpeed = 1f;
    private const float ClimbBlockThreshold = 0.5f;
    private const int DisableVaultingFlag = 47;
    private const int DisableAutoVaultingFlag = 102;
    private const int DisableLadderClimbingFlag = 146;

    private float _multiplier = NormalSpeed;


    public void SetMultiplier(float multiplier)
    {
        _multiplier = multiplier;
    }

    public async Task OnTickAsync()
    {
        int ped = PlayerPedId();
        bool tooWeakToClimb = _multiplier < ClimbBlockThreshold;

        SetPedConfigFlag(ped, DisableLadderClimbingFlag, tooWeakToClimb);

        if (_multiplier >= NormalSpeed)
        {
            await BaseScript.Delay(IdleIntervalMilliseconds);
            return;
        }

        SetPedMoveRateOverride(ped, _multiplier);

        if (tooWeakToClimb)
        {
            SetPedResetFlag(ped, DisableVaultingFlag, true);
            SetPedResetFlag(ped, DisableAutoVaultingFlag, true);
        }
    }
}
