using System;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Effects;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class EffectsPublisher
{
    private const int Decimals = 2;

    private readonly Player _player;
    private bool _hasPublished;
    private float _lastShiver;
    private float _lastBlur;
    private float _lastSpeedMultiplier;
    private float _lastFlies;


    public EffectsPublisher(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Publish(BodyEffects effects)
    {
        float shiver = Round(effects.Shiver);
        float blur = Round(effects.Blur);
        float speedMultiplier = Round(effects.SpeedMultiplier);
        float flies = Round(effects.Flies);

        if (_hasPublished 
            && shiver == _lastShiver 
            && blur == _lastBlur 
            && speedMultiplier == _lastSpeedMultiplier
            && flies == _lastFlies)
            return;

        _hasPublished = true;
        _lastShiver = shiver;
        _lastBlur = blur;
        _lastSpeedMultiplier = speedMultiplier;
        _lastFlies = flies;

        _player.TriggerEvent(SyncEvents.EffectsUpdated, shiver, blur, speedMultiplier, flies);
    }

    private static float Round(float value)
    {
        return (float)Math.Round(value, Decimals);
    }
}
