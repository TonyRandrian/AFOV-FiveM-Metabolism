using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Contracts.States;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class GroundShotController
{
    private readonly ActiveCharacters _characters;


    public GroundShotController(ActiveCharacters characters)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.GroundShotFired] += new Action<Player, float, float, float>(OnGroundShotFired);
    }

    private void OnGroundShotFired([FromSource] Player player, float x, float y, float z)
    {
        CharacterState? character = _characters.Find(player);

        if (character is null || character.IsDead)
            return;

        BaseScript.TriggerClientEvent(SyncEvents.GroundShot, 
            PlayerIdentity.ServerIdOf(player), x, y, z);
    }
}
