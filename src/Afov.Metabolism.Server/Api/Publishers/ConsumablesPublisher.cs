using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Contracts.Dtos;
using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Core.Treatment;

using CitizenFX.Core;

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class ConsumablesPublisher
{
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
    };

    private readonly Player _player;
    private readonly IReadOnlyList<Consumable> _consumables;
    private readonly IInventoryGateway _inventory;
    private string _lastPublished = string.Empty;


    public ConsumablesPublisher(
        Player player, 
        IReadOnlyList<Consumable> consumables,
        IInventoryGateway inventory)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
        _consumables = consumables ?? throw new ArgumentNullException(nameof(consumables));
        _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
    }

    public void Publish(string characterId)
    {
        IEnumerable<ConsumableDto> items = _consumables.Select(
            consumable => new ConsumableDto(consumable.Id,  _inventory.CountOf(characterId, consumable.Id)));
        string json = JsonConvert.SerializeObject(items, JsonSettings);

        if (json == _lastPublished)
            return;

        _lastPublished = json;
        _player.TriggerEvent(SyncEvents.ConsumablesUpdated, json);
    }
}
