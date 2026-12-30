using System;

using Afov.Metabolism.Core.Characters;

using static CitizenFX.Core.Native.API;

using CitizenFX.Core;
using Afov.Metabolism.Server.Networking;
using Afov.Metabolism.Contracts.States;

namespace Afov.Metabolism.Server.Integrations;

internal sealed class PlayerEquipment
{
    private readonly ActiveCharacters _characters;
    private readonly PlayerList _players;
    private readonly string _loadGaugeId;


    public PlayerEquipment(ActiveCharacters characters, PlayerList players, string loadGaugeId)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _loadGaugeId = loadGaugeId ?? throw new ArgumentNullException(nameof(loadGaugeId));
    }

    public void Listen()
    {
        AddStateBagChangeHandler(PlayerStates.CarriedKg, null, new Action<string, string, object?>(OnChanged));
        AddStateBagChangeHandler(PlayerStates.ClothingCelsius, null, new Action<string, string, object?>(OnChanged));
    }

    public void Read(Player player)
    {
        Apply(player, PlayerStates.CarriedKg, player.State.ReadNumber(PlayerStates.CarriedKg));
        Apply(player, PlayerStates.ClothingCelsius, player.State.ReadNumber(PlayerStates.ClothingCelsius));
    }

    private void OnChanged(string bagName, string key, object? value)
    {
        int playerId = GetPlayerFromStateBagName(bagName);

        if (playerId != 0)
            Apply(_players[playerId], key, StateBagExtensions.ToNumber(value));
    }

    private void Apply(Player player, string key, float? number)
    {
        CharacterState? character = _characters.Find(player);

        if (character is null)
            return;

        float value = Math.Max(0f, number ?? 0f);

        if (key == PlayerStates.CarriedKg)
            character.Gauges.Get(_loadGaugeId).SetValue(value);
        else
            character.Wear(value);
    }
}
