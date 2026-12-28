using Afov.Metabolism.Core.Characters;
using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class GaugeInfluenceRule
{
    public string SourceGaugeId { get; }
    public string TargetGaugeId { get; }
    public EffectRange DrainPerSecond { get; }
    public PlayerActivity Activity { get; }


    public GaugeInfluenceRule(
        string sourceGaugeId,
        string targetGaugeId,
        EffectRange drainPerSecond,
        PlayerActivity activity = PlayerActivity.None)
    {
        SourceGaugeId = Guard.NotBlank(sourceGaugeId, nameof(sourceGaugeId));
        TargetGaugeId = Guard.NotBlank(targetGaugeId, nameof(targetGaugeId));
        DrainPerSecond = Guard.NotNull(drainPerSecond, nameof(drainPerSecond));
        Activity = activity;
    }

    public bool AppliesTo(CharacterState state)
    {
        return Activity == PlayerActivity.None || state.Activity.IsActive(Activity);
    }
}
