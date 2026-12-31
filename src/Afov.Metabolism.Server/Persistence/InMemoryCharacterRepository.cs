using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters.Snapshot;
using Afov.Metabolism.Core.Ports;

namespace Afov.Metabolism.Server.Persistence;

public sealed class InMemoryCharacterRepository : ICharacterRepository
{
    private readonly Dictionary<string, CharacterSnapshot> _saved = [with(StringComparer.Ordinal)];


    public CharacterSnapshot? Load(string characterId)
    {
        return _saved.TryGetValue(characterId, out CharacterSnapshot? snapshot) ? snapshot : null;
    }

    public void Save(string characterId, CharacterSnapshot snapshot)
    {
        _saved[characterId] = snapshot;
    }
}