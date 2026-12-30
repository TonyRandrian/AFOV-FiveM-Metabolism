using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class LifePublisher
{
    private readonly Player _player;
    private bool _wasDead;
    private bool _hadAccident;


    public LifePublisher(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Publish(CharacterState character)
    {
        if (character.IsDead && !_wasDead)
            _player.TriggerEvent(SyncEvents.CharacterDied);

        if (character.Effects.BladderAccident && !_hadAccident)
            BaseScript.TriggerClientEvent(SyncEvents.BladderAccident, PlayerIdentity.ServerIdOf(_player));

        _wasDead = character.IsDead;
        _hadAccident = character.Effects.BladderAccident;
    }
}
