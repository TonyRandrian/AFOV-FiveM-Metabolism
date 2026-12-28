using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class ActivityController
{
    private readonly ActiveCharacters _characters;


    public ActivityController(ActiveCharacters characters)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.ActivityChanged] += new Action<Player, bool, bool>(OnActivityChanged);
    }

    private void OnActivityChanged([FromSource] Player player, bool isSprinting, bool isUnderwater)
    {
        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

        if (character is null)
            return;

        PlayerActivity activity = PlayerActivity.None;

        if (isSprinting)
            activity |= PlayerActivity.Sprinting;

        if (isUnderwater)
            activity |= PlayerActivity.Underwater;

        character.Activity.Set(activity);
    }
}
