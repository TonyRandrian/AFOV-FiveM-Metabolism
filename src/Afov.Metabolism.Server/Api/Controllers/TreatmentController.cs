using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class TreatmentController
{
    private readonly ActiveCharacters _characters;
    private readonly TreatmentApplier _treatment;
    private readonly ClientSubscriptions _clientSubscriptions;


    public TreatmentController(
        ActiveCharacters characters, 
        TreatmentApplier treatment, 
        ClientSubscriptions clientSubscriptions)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _treatment = treatment ?? throw new ArgumentNullException(nameof(treatment));
        _clientSubscriptions = clientSubscriptions ?? throw new ArgumentNullException(nameof(clientSubscriptions));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.ConsumableUsed] += new Action<Player, string?, string?>(OnConsumableUsed);
    }

    private void OnConsumableUsed([FromSource] Player player, string? consumableId, string? zoneId)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);
        CharacterState? character = _characters.Find(characterId);

        if (character is null || consumableId is null || zoneId is null)
            return;

        if (_treatment.Apply(characterId, character, consumableId, zoneId))
            _clientSubscriptions.Publish(characterId);
    }
}
