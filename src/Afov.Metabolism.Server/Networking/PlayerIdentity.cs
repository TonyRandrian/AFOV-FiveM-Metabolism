using System;
using System.Globalization;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Networking;

internal static class PlayerIdentity
{
    private const string TemporaryPrefix = "session:";


    ///Gets a stable identifier for the specified player.The player for which to obtain an identifier.The player's license identifier, or a session identifier when no license is available.
    public static string CharacterIdOf(Player player)
    {
        string? license = player.Identifiers["license"];

        return string.IsNullOrEmpty(license)
            ? TemporaryPrefix + player.Handle
            : $"license:{license}";
    }

    /// Changes at every connection: use it to designate a connected player in an event
    public static int ServerIdOf(Player player)
    {
        return int.Parse(player.Handle);
    }

    public static bool IsTemporary(string characterId)
    {
        return characterId.StartsWith(TemporaryPrefix, StringComparison.Ordinal);
    }
}
