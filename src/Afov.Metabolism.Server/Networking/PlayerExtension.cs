using Afov.Metabolism.Core.Characters;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Networking;

internal static class PlayerExtension
{
    private const string ChatAddMessageEvent = "chat:addMessage";


    public static CharacterState? Find(this ActiveCharacters characters, Player player)
    {
        return characters.Find(PlayerIdentity.CharacterIdOf(player));
    }

    public static void SendChatMessage(this Player player, string title, string text)
    {
        player.TriggerEvent(ChatAddMessageEvent, new { args = new[] { title, text } });
    }
}
