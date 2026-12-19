using System;
using System.Threading.Tasks;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class MovementSpeedActuator
{
    private const float ClimbBlockThreshold = 0.5f;
    private const int DisableVaultingFlag = 47;
    private const int DisableAutoVaultingFlag = 102;
    private const int DisableLadderClimbingFlag = 146;

    private float _multiplier = 1f;

    
    public void SetMultiplier(float multiplier)
    {
        _multiplier = Math.Max(0f, Math.Min(1f, multiplier));
    }

    public Task OnTickAsync()
    {
        int ped = PlayerPedId();
        bool tooWeakToClimb = _multiplier < ClimbBlockThreshold;

        if (_multiplier < 1f)
            SetPedMoveRateOverride(ped, _multiplier);

        if (tooWeakToClimb)
        {
            SetPedResetFlag(ped, DisableVaultingFlag, true);
            SetPedResetFlag(ped, DisableAutoVaultingFlag, true);
        }

        SetPedConfigFlag(ped, DisableLadderClimbingFlag, tooWeakToClimb);

        return Task.FromResult(0);
    }
}
