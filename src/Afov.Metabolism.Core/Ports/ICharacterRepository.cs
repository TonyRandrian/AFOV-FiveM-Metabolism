using Afov.Metabolism.Core.Characters.Snapshot;

namespace Afov.Metabolism.Core.Ports;

public interface ICharacterRepository
{
    /// Returns null when the character was never saved
    CharacterSnapshot? Load(string characterId);
    void Save(string characterId, CharacterSnapshot snapshot);
}
