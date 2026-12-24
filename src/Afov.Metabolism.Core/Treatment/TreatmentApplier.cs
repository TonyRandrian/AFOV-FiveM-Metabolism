using System;
using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;
using Afov.Metabolism.Core.Damage;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Core.Vitals;

namespace Afov.Metabolism.Core.Treatment;

public sealed class TreatmentApplier
{
    private readonly Dictionary<string, Consumable> _consumables = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly BodyZoneMap _zones;
    private readonly IInventoryGateway _inventory;
    private readonly string _healthGaugeId;


    public TreatmentApplier(
        IEnumerable<Consumable> consumables, 
        BodyZoneMap zones,
        IInventoryGateway inventory,
        string healthGaugeId)
    {
        Guard.NotNull(consumables, nameof(consumables));
        _zones = Guard.NotNull(zones, nameof(zones));
        _inventory = Guard.NotNull(inventory, nameof(inventory));
        _healthGaugeId = Guard.NotBlank(healthGaugeId, nameof(healthGaugeId));

        foreach (Consumable consumable in consumables)
            _consumables.Add(consumable.Id, consumable);
    }

    public bool Apply(string characterId, CharacterState state, string consumableId, string zoneId)
    {
        Guard.NotNull(state, nameof(state));

        if (state.IsDead
            || !_consumables.TryGetValue(consumableId, out Consumable? consumable)
            || _zones.Find(zoneId) is not BodyZone zone)
            return false;

        Gauge health = state.Gauges.Get(_healthGaugeId);
        Gauge zoneHealth = state.Gauges.Get(zone.GaugeId);

        if (health.IsFull && zoneHealth.IsFull)
            return false;

        if (!_inventory.TryConsume(characterId, consumable.Id))
            return false;

        health.Increase(consumable.HealthHeal);
        zoneHealth.Increase(consumable.ZoneHeal);

        return true;
    }
}
