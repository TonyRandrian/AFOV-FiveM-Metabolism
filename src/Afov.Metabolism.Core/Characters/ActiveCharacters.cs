using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Ports;

namespace Afov.Metabolism.Core.Characters;

public sealed class ActiveCharacters
{
    private readonly Dictionary<string, CharacterState> _characters = [with(StringComparer.Ordinal)];
    private readonly ICharacterRepository _repository;
    private readonly CharacterFactory _factory;

    public IReadOnlyDictionary<string, CharacterState> All => _characters;


    public ActiveCharacters(ICharacterRepository repository, CharacterFactory factory)
    {
        _repository = Guard.NotNull(repository, nameof(repository));
        _factory = Guard.NotNull(factory, nameof(factory));
    }

    public CharacterState Join(string characterId)
    {
        Guard.NotBlank(characterId, nameof(characterId));

        if (_characters.TryGetValue(characterId, out CharacterState? active))
            return active;

        CharacterState state = _repository.Load(characterId) ?? _factory.CreateNew();
        _characters.Add(characterId, state);

        return state;
    }

    public  bool Leave(string characterId)
    {
        Guard.NotBlank(characterId, nameof(characterId));

        if (!_characters.TryGetValue(characterId, out CharacterState? state))
            return false;

        state.GaugeChanges.StopEndless();

        _repository.Save(characterId, state);
        _characters.Remove(characterId);

        return true;
    }

    public CharacterState? Find(string characterId)
    {
        Guard.NotNull(characterId, nameof(characterId));

        return _characters.TryGetValue(characterId, out CharacterState? state) ? state : null; 
    }
}
