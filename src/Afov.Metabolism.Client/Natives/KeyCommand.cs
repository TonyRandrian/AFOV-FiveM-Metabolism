using System;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Natives;

internal static class KeyCommand
{
    private const string Keyboard = "keyboard";


    /// The player can change the key in the game settings, where the description is shown
    public static void Register(string command, string description, string defaultKey, Action action)
    {
        RegisterCommand(command, action, false);
        RegisterKeyMapping(command, description, Keyboard, defaultKey);
    }
}
