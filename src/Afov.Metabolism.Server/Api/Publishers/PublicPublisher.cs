using System;
using System.Collections.Generic;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Vitals;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class PublicPublisher
{
    private readonly int _playerId;
    private readonly Dictionary<string, GaugeState> _lastStates = [with(StringComparer.OrdinalIgnoreCase)];
    private bool _wasDead;


    public PublicPublisher(Player player)
    {
        _playerId = int.Parse((player ?? 
            throw new ArgumentNullException(nameof(player))).Handle);
    }

    public void Publish(CharacterState character)
    {
        if (character.IsDead && !_wasDead)
            BaseScript.TriggerEvent(PublicEvents.Died, _playerId);

        _wasDead = character.IsDead;

        foreach (Gauge gauge in character.Gauges.All)
            PublishState(gauge);
    }

    private void PublishState(Gauge gauge)
    {
        GaugeState state = gauge.State;
        bool isKnown = _lastStates.TryGetValue(gauge.Id, out GaugeState lastState);
        _lastStates[gauge.Id] = state;

        if (isKnown && state != lastState)
            BaseScript.TriggerEvent(PublicEvents.GaugeStateChanged, _playerId, gauge.Id, state.ToString());
    }
}
