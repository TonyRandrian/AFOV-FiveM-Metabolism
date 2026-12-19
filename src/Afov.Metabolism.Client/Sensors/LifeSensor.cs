using System.Threading.Tasks;

using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Sensors;

internal sealed class LifeSensor
{
    private const int IntervalMilliseconds = 250;
    private bool _wasDead;


    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        bool isDead = API.IsEntityDead(API.PlayerPedId());

        if (isDead == _wasDead)
            return;

        _wasDead = isDead;
        BaseScript.TriggerServerEvent(isDead ? SyncEvents.PlayerDied : SyncEvents.PlayerRespawned);
    }
}
