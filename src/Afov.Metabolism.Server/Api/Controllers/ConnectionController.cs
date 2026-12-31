using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Server.Api.Publishers;
using Afov.Metabolism.Server.Integrations;
using Afov.Metabolism.Server.Networking;
using Afov.Metabolism.Server.Persistence;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class ConnectionController
{
    private readonly CharacterPersistence _persistence;
    private readonly ClientSubscriptions _clientSubscriptions;
    private readonly ILogger _logger;
    private readonly PlayerEquipment _equipment;


    public ConnectionController(
        CharacterPersistence persistence,
        ClientSubscriptions clientSubscriptions,
        PlayerEquipment equipment,
        ILogger logger)
    {
        _persistence = persistence ?? throw new ArgumentNullException(nameof(persistence));
        _clientSubscriptions = clientSubscriptions ?? throw new ArgumentNullException(nameof(clientSubscriptions));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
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
        _persistence.Leave(characterId);

        _logger.Info($"{player.Name} left ({reason})");
    }

    private void Join(Player player)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);

        _persistence.Join(characterId, () =>
        {
            _equipment.Read(player);
            _logger.Info($"{player.Name} joined as {characterId}");
        });
    }
}
