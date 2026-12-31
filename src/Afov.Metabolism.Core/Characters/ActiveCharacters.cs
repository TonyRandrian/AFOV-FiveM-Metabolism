using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Characters;

/// The characters that are in the game right now
public sealed class ActiveCharacters
{
    private readonly Dictionary<string, CharacterState> _characters = [with(StringComparer.Ordinal)];

    public IReadOnlyDictionary<string, CharacterState> All => _characters;


    public void Add(string characterId, CharacterState state)
    {
        Guard.NotBlank(characterId, nameof(characterId));
        Guard.NotNull(state, nameof(state));

        _characters.Add(characterId, state);
    }

    /// Returns the removed character, or null when it was not in the game
    public CharacterState? Remove(string characterId)
    {
        CharacterState? state = Find(characterId);
        _characters.Remove(characterId);

        return state;
    }

    public CharacterState? Find(string characterId)
    {
        Guard.NotNull(characterId, nameof(characterId));

        return _characters.TryGetValue(characterId, out CharacterState? state) ? state : null; 
    }
}
