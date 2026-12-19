using System;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class LifeListener
{
    private readonly DeathActuator _death;


    public LifeListener(DeathActuator death)
    {
        _death = death ?? throw new ArgumentNullException(nameof(death));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.CharacterDied] += new Action(OnCharacterDied);
    }

    private void OnCharacterDied()
    {
        _death.RequestDeath();
    }
}
