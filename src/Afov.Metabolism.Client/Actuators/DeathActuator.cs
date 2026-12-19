using System.Threading.Tasks;

using CitizenFX.Core;
using CitizenFX.Core.Native;
using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class DeathActuator
{
    private const int IntervalMilliseconds = 250;
    private const int DrowningRagdollMilliseconds = 3000;

    private bool _deathRequested;


    public void RequestDeath()
    {
        _deathRequested = true;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        if (!_deathRequested)
            return;

        _deathRequested = false;
        int ped = PlayerPedId();

        if (IsEntityDead(ped))
            return;

        if (IsEntityInWater(ped))
        {
            SetPedToRagdoll(ped, DrowningRagdollMilliseconds, 
                DrowningRagdollMilliseconds, 0, true, true, false);
            await BaseScript.Delay(DrowningRagdollMilliseconds);
        }

        SetEntityHealth(ped, 0);
    }
}
