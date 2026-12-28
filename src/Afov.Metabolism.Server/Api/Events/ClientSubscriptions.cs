using System;
using System.Collections.Generic;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Events;

internal sealed class ClientSubscriptions
{
    private readonly ActiveCharacters _characters;
    private readonly IReadOnlyList<Consumable> _consumableTypes;
    private readonly IInventoryGateway _inventory;
    private readonly Dictionary<string, GaugesPublisher> _gauges = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, EffectsPublisher> _effects = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, LifePublisher> _life = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, ConsumablesPublisher> _consumables = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, PublicPublisher> _public = [with(StringComparer.Ordinal)];


    public ClientSubscriptions(
        ActiveCharacters characters,
        IReadOnlyList<Consumable> consumableTypes,
        IInventoryGateway inventory)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _consumableTypes = consumableTypes ?? throw new ArgumentNullException(nameof(consumableTypes));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.ClientReady] += new Action<Player>(OnClientReady);
        eventHandlers["playerDropped"] += new Action<Player, string>(OnPlayerDropped);
    }

    public void PublishAll()
    {
        foreach (string characterId in _gauges.Keys)
            Publish(characterId);
    }

    private void OnClientReady([FromSource] Player player)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _gauges[characterId] = new GaugesPublisher(player);
        _effects[characterId] = new EffectsPublisher(player);
        _life[characterId] = new LifePublisher(player);
        _consumables[characterId] = new ConsumablesPublisher(player, _consumableTypes, _inventory);
        _public[characterId] = new PublicPublisher(player);
        Publish(characterId);
    }

    private void OnPlayerDropped([FromSource] Player player, string reason)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _gauges.Remove(characterId);
        _effects.Remove(characterId);
        _life.Remove(characterId);
        _consumables.Remove(characterId);
        _public.Remove(characterId);
    }

    public void Publish(string characterId)
    {
        CharacterState? character = _characters.Find(characterId);

        if (character is null)
            return;

        _gauges[characterId].Publish(character.Gauges);
        _effects[characterId].Publish(character.Effects);
        _life[characterId].Publish(character);
        _consumables[characterId].Publish(characterId);
        _public[characterId].Publish(character);
    }
}