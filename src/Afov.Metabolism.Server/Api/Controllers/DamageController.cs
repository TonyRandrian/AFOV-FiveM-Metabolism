using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Damage;
using Afov.Metabolism.Server.Networking;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Controllers;

internal sealed class DamageController
{
    private readonly ActiveCharacters _characters;
    private readonly DamageApplier _damage;


    public DamageController(ActiveCharacters characters, DamageApplier damage)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _damage = damage ?? throw new ArgumentNullException(nameof(damage));
    }

    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.PlayerDamaged] += new Action<Player, float, string, int>(OnPlayerDamaged);
    }

    private void OnPlayerDamaged([FromSource] Player player, float amount, string source, int bone)
    {
        CharacterState? character = _characters.Find(PlayerIdentity.CharacterIdOf(player));

        if (character is null)
            return;

        _damage.Apply(character, source, amount, bone);
    }
}
