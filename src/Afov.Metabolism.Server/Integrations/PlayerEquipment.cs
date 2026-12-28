using System;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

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

    public void ReadAll()
    {
        foreach (Player player in _players)
        {
            CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

            if (character is null)
                continue;

            character.Gauges.Get(_loadGaugeId).SetValue(ReadPositive(player, CarriedKgKey));
            character.Wear(ReadPositive(player, ClothingCelsiusKey));
        }
    }

    private static float ReadPositive(Player player, string key)
    {
        return Math.Max(0f, player.State.ReadNumber(key) ?? 0f);
    }
}
