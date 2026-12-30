using System.Collections.Generic;

using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Ports;
using Afov.Metabolism.Core.Treatment;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

/// Everything the server sends about one player
internal sealed class PlayerPublishers
{
    private readonly GaugesPublisher _gauges;
    private readonly LifePublisher _life;
    private readonly EffectsPublisher _effects;
    private readonly ConsumablesPublisher _consumables;
    private readonly PublicPublisher _public;


    public PlayerPublishers(
        Player player,
        IReadOnlyList<Consumable> consumableTypes,
        IInventoryGateway inventory)
    {
        _gauges = new GaugesPublisher(player);
        _life = new LifePublisher(player);
        _effects = new EffectsPublisher(player);
        _consumables = new ConsumablesPublisher(player, consumableTypes, inventory);
        _public = new PublicPublisher(player);
    }

    public void Publish(string characterId, CharacterState character)
    {
        _gauges.Publish(character.Gauges);
        _life.Publish(character);
        _effects.Publish(character.Effects);
        _consumables.Publish(characterId);
        _public.Publish(character);
    }
}
