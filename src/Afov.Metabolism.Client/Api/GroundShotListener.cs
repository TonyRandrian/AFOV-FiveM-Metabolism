using System;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class GroundShotListener
{
    private readonly GroundShootingActuator _groundShooting;


    public GroundShotListener(GroundShootingActuator groundShooting)
    {
        _groundShooting = groundShooting ?? throw new ArgumentNullException(nameof(groundShooting));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.GroundShot] += new Action<int, float, float, float>(OnGroundShot);
    }

    private void OnGroundShot(int serverId, float x, float y, float z)
    {
        _groundShooting.Show(serverId, new Vector3(x, y, z));
    }
}
