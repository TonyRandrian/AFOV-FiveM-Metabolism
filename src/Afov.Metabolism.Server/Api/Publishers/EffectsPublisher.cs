using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Contracts.Events;
using Afov.Metabolism.Core.Effects;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Api.Publishers;

internal sealed class EffectsPublisher
{
    private const int Decimals = 2;
    private static readonly ActionRestriction[] AllRestrictions =
        [.. Enum.GetValues(typeof(ActionRestriction)).Cast<ActionRestriction>().Where(restriction => restriction != ActionRestriction.None)];

    private readonly Player _player;
    private bool _hasPublishedIntensities;
    private float _lastShiver;
    private float _lastBlur;
    private float _lastSpeedMultiplier;
    private float _lastFlies;
    private float _lastDrowsiness;
    private bool _hasPublishedAnimations;
    private string? _lastWalkStyle;
    private BodyAnimation? _lastAnimation;
    private bool _hasPublishedRestrictions;
    private ActionRestriction _lastRestrictions;


    public EffectsPublisher(Player player)
    {
        _player = player ?? throw new ArgumentNullException(nameof(player));
    }

    public void Publish(BodyEffects effects)
    {
        PublishIntensities(effects);
        PublishAnimations(effects);
        PublishRestrictions(effects);
    }

    private void PublishIntensities(BodyEffects effects)
    {
        float shiver = Round(effects.Shiver);
        float blur = Round(effects.Blur);
        float speedMultiplier = Round(effects.SpeedMultiplier);
        float flies = Round(effects.Flies);
        float drowsiness = Round(effects.Drowsiness);

        if (_hasPublishedIntensities
            && shiver == _lastShiver
            && blur == _lastBlur
            && speedMultiplier == _lastSpeedMultiplier
            && flies == _lastFlies
            && drowsiness == _lastDrowsiness)
            return;

        _hasPublishedIntensities = true;
        _lastShiver = shiver;
        _lastBlur = blur;
        _lastSpeedMultiplier = speedMultiplier;
        _lastFlies = flies;
        _lastDrowsiness = drowsiness;

        _player.TriggerEvent(SyncEvents.EffectsUpdated, shiver, blur, speedMultiplier, flies, drowsiness);
    }

    private void PublishAnimations(BodyEffects effects)
    {
        if (_hasPublishedAnimations
            && effects.WalkStyle == _lastWalkStyle
            && effects.Animation == _lastAnimation)
            return;

        _hasPublishedAnimations = true;
        _lastWalkStyle = effects.WalkStyle;
        _lastAnimation = effects.Animation;

        List<string> clips = [.. effects.Animation?.Clips ?? []];

        _player.TriggerEvent(
            SyncEvents.AnimationsUpdated,
            effects.WalkStyle ?? string.Empty,
            clips,
            effects.Animation?.LoopLastClip ?? false,
            effects.Animation?.IntervalSeconds ?? 0f);
    }

    private void PublishRestrictions(BodyEffects effects)
    {
        if (_hasPublishedRestrictions && effects.Restrictions == _lastRestrictions)
            return;

        _hasPublishedRestrictions = true;
        _lastRestrictions = effects.Restrictions;

        _player.TriggerEvent(SyncEvents.RestrictionsUpdated, NamesOf(effects.Restrictions));
    }

    private static List<string> NamesOf(ActionRestriction restrictions)
    {
        return [.. AllRestrictions
            .Where(restriction => (restrictions & restriction) != 0)
            .Select(restriction => restriction.ToString())];
    }

    private static float Round(float value)
    {
        return (float)Math.Round(value, Decimals);
    }
}
