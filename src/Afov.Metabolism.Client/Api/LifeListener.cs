using System;

using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class LifeListener
{
    private readonly DeathActuator _death;
    private readonly BladderAccidentActuator _accident;


    public LifeListener(DeathActuator death, BladderAccidentActuator accident)
    {
        _death = death ?? throw new ArgumentNullException(nameof(death));
        _accident = accident ?? throw new ArgumentNullException(nameof(accident));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.CharacterDied] += new Action(OnCharacterDied);
        eventHandlers[SyncEvents.BladderAccident] += new Action<int>(OnBladderAccident);
    }

    private void OnCharacterDied()
    {
        _death.RequestDeath();
    }

    private void OnBladderAccident(int serverId)
    {
        _accident.Show(serverId);
    }
}
