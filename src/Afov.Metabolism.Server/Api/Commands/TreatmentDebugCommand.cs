using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Treatment;
using Afov.Metabolism.Server.Integrations;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Server.Api.Commands;

internal sealed class TreatmentDebugCommand
{
    private const string CommandName = "treatment";
    private const string Usage = "Usage: /treatment give <item> <quantity> or /treatment use <item> <zone>";

    private readonly ActiveCharacters _characters;
    private readonly PlayerList _players;
    private readonly IReadOnlyList<Consumable> _consumables;
    private readonly InMemoryInventory _inventory;
    private readonly TreatmentApplier _treatment;


    public TreatmentDebugCommand(
        ActiveCharacters characters,
        PlayerList players,
        IReadOnlyList<Consumable> consumables,
        InMemoryInventory inventory,
        TreatmentApplier treatment)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _consumables = consumables ?? throw new ArgumentNullException(nameof(consumables));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
        _treatment = treatment ?? throw new ArgumentNullException(nameof(treatment));
    }

    public void Register()
    {
        API.RegisterCommand(CommandName, new Action<int, List<object>, string>(OnCommand), false);
    }

    private void OnCommand(int source, List<object> args, string rawCommand)
    {
        if (source <= 0)
            return;

        Player player = _players[source];
        string[] words = [.. args.Select(arg => arg?.ToString() ?? string.Empty)];
        string answer = words.Length == 3 ? Execute(player, words[0], words[1], words[2]) : Usage;

        player.TriggerEvent("chat:addMessage", new { args = new[] { "Treatment", answer } });
    }

    private string Execute(Player player, string action, string itemId, string argument)
    {
        return action switch
        {
            "give" => Give(player, itemId, argument),
            "use" => Use(player, itemId, argument),
            _ => Usage,
        };
    }

    private string Give(Player player, string itemId, string rawQuantity)
    {
        Consumable? consumable = _consumables.FirstOrDefault(
            item => string.Equals(item.Id, itemId, StringComparison.OrdinalIgnoreCase));

        if (consumable is null)
            return $"Unknown item '{itemId}', expected one of: {string.Join(", ", _consumables.Select(item => item.Id))}";

        if (!int.TryParse(rawQuantity, out int quantity) || quantity <= 0)
            return $"'{rawQuantity}' is not a valid quantity";

        string characterId = PlayerIdentity.CharacterIdOf(player);
        _inventory.Add(characterId, consumable.Id, quantity);

        return $"{consumable.Id}: {_inventory.CountOf(characterId, consumable.Id)}";
    }

    private string Use(Player player, string itemId, string zoneId)
    {
        string characterId = PlayerIdentity.CharacterIdOf(player);
        CharacterState? character = _characters.Find(characterId);

        return character is not null && _treatment.Apply(characterId, character, itemId, zoneId)
            ? $"{itemId} used on {zoneId}"
            : $"{itemId} not used on {zoneId}: none left, nothing to heal or unknown name";
    }
}
