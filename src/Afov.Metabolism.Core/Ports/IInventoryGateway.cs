namespace Afov.Metabolism.Core.Ports;

public interface IInventoryGateway
{
    int CountOf(string characterId, string itemId);
    bool TryConsume(string characterId, string itemId);
}
