using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

public sealed class ClientSubscriptions
{
    private readonly ActiveCharacters _characters;
    private readonly IReadOnlyList<Consumable> _consumableTypes;
    private readonly IInventoryGateway _inventory;
    private readonly Dictionary<string, PlayerPublishers> _publishers = [with(StringComparer.Ordinal)];


    public ClientSubscriptions(
        ActiveCharacters characters,
        IReadOnlyList<Consumable> consumableTypes,
        IInventoryGateway inventory)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _consumableTypes = consumableTypes ?? throw new ArgumentNullException(nameof(consumableTypes));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
    }

    public void PublishAll()
    {
        foreach (string characterId in _publishers.Keys)
            Publish(characterId);
    }

    public void Subscribe(Player player)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _publishers[characterId] = new PlayerPublishers(player, _consumableTypes, _inventory);
        Publish(characterId);
    }

    public void Unsubscribe(string characterId)
    {
        _publishers.Remove(characterId);
    }

    public void Publish(string characterId)
    {
        CharacterState? character = _characters.Find(characterId);

        if (character is not null
            && _publishers.TryGetValue(characterId, out PlayerPublishers? publishers))
            publishers.Publish(characterId, character);
    }
}