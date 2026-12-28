using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Integrations;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class ConnectionController
{
    private readonly ActiveCharacters _characters;
    private readonly ClientSubscriptions _clientSubscriptions;
    private readonly ILogger _logger;
    private readonly PlayerEquipment _equipment;


    public ConnectionController(
        ActiveCharacters characters,
        ClientSubscriptions clientSubscriptions,
        PlayerEquipment equipement,
        ILogger logger)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _clientSubscriptions = clientSubscriptions ?? throw new ArgumentNullException(nameof(clientSubscriptions));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _equipment = equipement ?? throw new ArgumentNullException(nameof(equipement));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers["playerJoining"] += new Action<Player, string>(OnPlayerJoining);
        eventHandlers[SyncEvents.ClientReady] += new Action<Player>(OnClientReady);
        eventHandlers["playerDropped"] += new Action<Player, string>(OnPlayerDropped);
    }

    public void JoinAlreadyConnected(PlayerList players)
    {
        foreach (Player player in players)
            Join(player);
    }

    private void OnClientReady([FromSource] Player player)
    {
        _clientSubscriptions.Subscribe(player);
    }

    private void OnPlayerJoining([FromSource] Player player, string oldId)
    {
        Join(player);
    }

    private void OnPlayerDropped([FromSource] Player player, string reason)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _clientSubscriptions.Unsubscribe(characterId);

        if (_characters.Leave(characterId))
            _logger.Info($"{player.Name} left ({reason}), character saved");
    }

    private void Join(Player player)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _characters.Join(characterId);
        _equipment.Read(player);
        _logger.Info($"{player.Name} joined as {characterId}");
    }
}
