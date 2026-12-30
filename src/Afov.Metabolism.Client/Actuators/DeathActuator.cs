using System;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Natives;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class DeathActuator
{
    private const int DrowningMilliseconds = 3000;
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
            Peds.MakeFall(ped, DrowningMilliseconds);
            await BaseScript.Delay(DrowningMilliseconds);
        }

        SetEntityHealth(ped, 0);
    }
}
