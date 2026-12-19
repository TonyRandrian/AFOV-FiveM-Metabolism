using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class LifePublisher
{
    private readonly Player _player;
    private bool _wasDead;


    public LifePublisher(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Publish(CharacterState character)
    {
        if (character.IsDead && !_wasDead)
            _player.TriggerEvent(SyncEvents.CharacterDied);

        _wasDead = character.IsDead;
    }
}
