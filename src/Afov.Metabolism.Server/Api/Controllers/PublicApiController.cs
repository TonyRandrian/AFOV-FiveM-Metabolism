using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Modifiers;
using Afov.Metabolism.Core.Vitals;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class PublicApiController
{
    private readonly ActiveCharacters _characters;
    private readonly PlayerList _players;
    private readonly ILogger _logger;


    public PublicApiController(ActiveCharacters characters, PlayerList players, ILogger logger)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[PublicEvents.AddToGauge] += new Action<string?, int, string, float>(OnAddToGauge);
        eventHandlers[PublicEvents.StartGaugeChange] += new Action<string?, int, string, string, float, float>(OnStartGaugeChange);
        eventHandlers[PublicEvents.StopGaugeChange] += new Action<string?, int, string>(OnStopGaugeChange);
        eventHandlers[PublicEvents.GetGauge] += new Action<string?, int, string, CallbackDelegate>(OnGetGauge);
    }

    private void OnGetGauge([FromSource] string? client, int playerId, string gaugeId, CallbackDelegate callback)
    {
        Handle(PublicEvents.GetGauge, client, playerId, character =>
        {
            Gauge gauge = character.Gauges.Get(gaugeId);
            callback(gauge.Value, gauge.State.ToString());
        });
    }

    private void OnStopGaugeChange([FromSource] string? client, int playerId, string changeId)
    {
        Handle(PublicEvents.StopGaugeChange, client, playerId, character => character.GaugeChanges.Stop(changeId));
    }

    private void OnStartGaugeChange([FromSource] string? client, int playerId, string changeId, string gaugeId, float amountPerSecond, float durationSeconds)
    {
        Handle(PublicEvents.StartGaugeChange, client, playerId, character =>
        {
            Gauge gauge = character.Gauges.Get(gaugeId);
            character.GaugeChanges.Start(new GaugeChange(changeId, gauge, amountPerSecond, durationSeconds));
        });
    }

    private void OnAddToGauge([FromSource] string? client, int playerId, string gaugeId, float amount)
    {
        Handle(PublicEvents.AddToGauge, client, playerId, character =>
        {
            if (!character.IsDead)
                character.Gauges.Get(gaugeId).Add(amount);
        });
    }

    private void Handle(string eventName, string? client, int playerId, Action<CharacterState> action)
    {
        if (client is not null)
        {
            _logger.Warning($"{eventName} refused: only server resources can call it, not a client ({client})");
            return;
        }

        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(_players[playerId]));

        if (character is null)
        {
            _logger.Warning($"{eventName} ignored: no character for player {playerId}");
            return;
        }

        try
        {
            action(character);
        }
        catch (Exception exception)
        {
            _logger.Warning($"{eventName} ignored: {exception.Message}");
        }
    }
}
