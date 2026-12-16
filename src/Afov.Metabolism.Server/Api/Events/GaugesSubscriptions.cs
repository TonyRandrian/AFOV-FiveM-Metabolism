using System;
using System.Collections.Generic;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Events;

internal sealed class GaugesSubscriptions
{
    private readonly ActiveCharacters _characters;
    private readonly Dictionary<string, GaugesPublisher> _publishers = [with(StringComparer.Ordinal)];


    public GaugesSubscriptions(ActiveCharacters characters)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.ClientReady] += new Action<Player>(OnClientReady);
        eventHandlers["playerDropped"] += new Action<Player, string>(OnPlayerDropped);
    }

    public void PublishAll()
    {
        foreach (KeyValuePair<string, GaugesPublisher> subscription in _publishers)
            Publish(subscription.Key, subscription.Value);
    }

    private void OnClientReady([FromSource] Player player)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        GaugesPublisher publisher = new(player);
        _publishers[characterId] = publisher;
        Publish(characterId, publisher);
    }

    private void OnPlayerDropped([FromSource] Player player, string reason)
    {
        _publishers.Remove(PlayerIdentity.CharacterIdOf(player));
    }

    private void Publish(string characterId, GaugesPublisher publisher)
    {
        CharacterState? character = _characters.Find(characterId);

        if (character is not null)
            publisher.Publish(character.Gauges);
    }
}