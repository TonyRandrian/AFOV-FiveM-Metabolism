using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Characters.Snapshot;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Server.Networking;

namespace Afov.Metabolism.Server.Persistence;

/// Loads a character when its player joins and saves it when the player leaves.
/// The repository is only called on the database thread, so the game never waits for it
internal sealed class CharacterPersistence
{
    private readonly Dictionary<string, Action> _joining = [with(StringComparer.Ordinal)];
    private readonly ActiveCharacters _characters;
    private readonly CharacterFactory _factory;
    private readonly ICharacterRepository _repository;
    private readonly DatabaseThread _database;


    public CharacterPersistence(
        ActiveCharacters characters,
        CharacterFactory factory,
        ICharacterRepository repository,
        DatabaseThread database)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    /// onJoined runs once the character is in the game, and never if the player leaves before that
    public void Join(string characterId, Action onJoined)
    {
        if (_characters.Find(characterId) is not null)
        {
            onJoined();
            return;
        }

        _joining[characterId] = onJoined;
        _database.Send(() => _repository.Load(characterId), snapshot =>
            FinishJoining(characterId, snapshot));
    }

    public void Leave(string characterId)
    {
        _joining.Remove(characterId);

        if (_characters.Remove(characterId) is not CharacterState state
            || PlayerIdentity.IsTemporary(characterId))
            return;

        CharacterSnapshot snapshot = state.TakeSnapshot();
        _database.Send(() => _repository.Save(characterId, snapshot));
    }

    private void FinishJoining(string characterId, CharacterSnapshot? snapshot)
    {
        if (!_joining.TryGetValue(characterId, out Action? onJoined))
            return;

        _joining.Remove(characterId);
        _characters.Add(characterId, snapshot is null ? _factory.CreateNew() :
            _factory.Restore(snapshot));

        onJoined();
    }
}
