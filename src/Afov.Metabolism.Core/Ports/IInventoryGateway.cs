namespace Afov.Metabolism.Core.Ports;

public interface IInventoryGateway
{
    bool TryConsume(string characterId, string itemId);
}
