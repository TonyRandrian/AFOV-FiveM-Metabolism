using System.Collections.Generic;

using Afov.Metabolism.Core.Ports;

namespace Afov.Metabolism.Server.Integrations;

internal sealed class InMemoryInventory : IInventoryGateway
{
    private readonly Dictionary<(string CharacterId, string ItemId), int> _quantities = [];


    public void Add(string characterId, string itemId, int quantity)
    {
        _quantities[(characterId, itemId)] = CountOf(characterId, itemId) + quantity;
    }

    public int CountOf(string characterId, string itemId)
    {
        return _quantities.TryGetValue((characterId, itemId), out int quantity) ? quantity : 0;
    }

    public bool TryConsume(string characterId, string itemId)
    {
        int quantity = CountOf(characterId, itemId);

        if (quantity == 0)
            return false;

        _quantities[(characterId, itemId)] = quantity - 1;
        return true;
    }
}
