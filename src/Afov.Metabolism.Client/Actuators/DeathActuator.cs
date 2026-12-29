using System;
using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class DeathActuator
{
    private const int DrowningRagdollMilliseconds = 3000;

    private readonly BodyAnimationActuator _bodyAnimation;


    public DeathActuator(BodyAnimationActuator bodyAnimation)
    {
        _bodyAnimation = bodyAnimation ?? throw new ArgumentNullException(nameof(bodyAnimation));
    }

    public void Kill()
    {
        _ = KillAsync(PlayerPedId());
    }

    private async Task KillAsync(int ped)
    {
        if (IsEntityDead(ped))
            return;

        _bodyAnimation.LeaveGround();

        if (IsEntityInWater(ped))
        {
            SetPedToRagdoll(ped, DrowningRagdollMilliseconds,
                DrowningRagdollMilliseconds, 0, true, true, false);

            await BaseScript.Delay(DrowningRagdollMilliseconds);
        }

        SetEntityHealth(ped, 0);
    }
}
