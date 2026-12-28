using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Vitals;
using Afov.Metabolism.Server.Integrations;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class LifeController
{
    private readonly ActiveCharacters _characters;
    private readonly string _healthGaugeId;
    private readonly PlayerEquipment _equipment;


    public LifeController(
        ActiveCharacters characters,
        PlayerEquipment equipement,
        string healthGaugeId)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _healthGaugeId = healthGaugeId ?? throw new ArgumentNullException(nameof(healthGaugeId));
        _equipment = equipement ?? throw new ArgumentNullException(nameof(equipement));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.PlayerDied] += new Action<Player>(OnPlayerDied);
        eventHandlers[SyncEvents.PlayerRespawned] += new Action<Player>(OnPlayerRespawned);
    }

    private void OnPlayerDied([FromSource] Player player)
    {
        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

        if (character is null || character.IsDead)
            return;

        Gauge health = character.Gauges.Get(_healthGaugeId);
        health.SetValue(health.Definition.Min);
    }

    private void OnPlayerRespawned([FromSource] Player player)
    {
        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

        if (character is null || !character.IsDead)
            return;

        character.Revive();
        _equipment.Read(player);
    }
}
