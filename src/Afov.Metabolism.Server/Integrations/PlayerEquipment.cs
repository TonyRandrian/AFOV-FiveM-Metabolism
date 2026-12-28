using System;

using Afov.Metabolism.Core.Characters;

using static CitizenFX.Core.Native.API;

using CitizenFX.Core;
using Afov.Metabolism.Server.Networking;

namespace Afov.Metabolism.Server.Integrations;

internal sealed class PlayerEquipment
{
    private const string CarriedKgKey = "metabolism:carriedKg";
    private const string ClothingCelsiusKey = "metabolism:clothingCelsius";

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
        AddStateBagChangeHandler(CarriedKgKey, null, new Action<string, string, object?>(OnChanged));
        AddStateBagChangeHandler(ClothingCelsiusKey, null, new Action<string, string, object?>(OnChanged));
    }

    public void Read(Player player)
    {
        Apply(player, CarriedKgKey, player.State.ReadNumber(CarriedKgKey));
        Apply(player, ClothingCelsiusKey, player.State.ReadNumber(ClothingCelsiusKey));
    }

    private void OnChanged(string bagName, string key, object? value)
    {
        int playerId = GetPlayerFromStateBagName(bagName);

        if (playerId != 0)
            Apply(_players[playerId], key, StateBagExtensions.ToNumber(value));
    }

    private void Apply(Player player, string key, float? number)
    {
        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

        if (character is null)
            return;

        float value = Math.Max(0f, number ?? 0f);

        if (key == CarriedKgKey)
            character.Gauges.Get(_loadGaugeId).SetValue(value);
        else
            character.Wear(value);
    }
}
