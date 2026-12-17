using System;
using System.Collections.Generic;
using System.Globalization;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Vitals;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Server.Api.Commands;

public sealed class GaugesDebugCommand
{
    private const string CommandName = "metabolism";
    private const string SetAction = "set";
    private const string ChatAddMessageEvent = "chat:addMessage";

    private readonly ActiveCharacters _characters;
    private readonly PlayerList _players;


    public GaugesDebugCommand(ActiveCharacters characters, PlayerList players)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _players = players ?? throw new ArgumentNullException(nameof(players));
    }

    public void Register()
    {
        API.RegisterCommand(CommandName, new Action<int, List<object>, string>(OnCommand), true);
    }

    private void OnCommand(int source, List<object> args, string rawCommand)
    {
        if (source <= 0)
            return;

        Player player = _players[source];
        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

        if (character is null)
        {
            SendToChat(player, "No metabolism state for you yet");
            return;
        }

        if (args.Count == 0)
            ShowGauges(player, character);
        else if (args.Count == 3 && args[0]?.ToString() == SetAction)
            SetGauge(player, character, args[1]?.ToString(), args[2]?.ToString());
        else
            SendToChat(player, $"Usage: /{CommandName} or /{CommandName} {SetAction} <gauge> <value>");
    }

    private static void ShowGauges(Player player, CharacterState character)
    {
        foreach (Gauge gauge in character.Gauges.All)
            SendToChat(player, $"{gauge.Id}: {gauge.Value:0.0} ({gauge.State})");
    }

    private static void SetGauge(Player player, CharacterState character, string? gaugeId, string? rawValue)
    {
        Gauge? gauge = gaugeId is null ? null : character.Gauges.Find(gaugeId);

        if (gauge is null)
        {
            SendToChat(player, $"Unknown gauge '{gaugeId}'");
            return;
        }

        if (!float.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
        {
            SendToChat(player, $"'{rawValue}' is not a number, use a dot for decimals (38.5)");
            return;
        }

        gauge.SetValue(value);
        SendToChat(player, $"{gauge.Id} set to {gauge.Value:0.0}");
    }

    private static void SendToChat(Player player, string text)
    {
        player.TriggerEvent(ChatAddMessageEvent, new { args = new[] { "Metabolism", text } });
    }
}