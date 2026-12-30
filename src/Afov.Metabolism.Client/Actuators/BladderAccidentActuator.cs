using System;
using System.Collections.Generic;

using static CitizenFX.Core.Native.API;

using Afov.Metabolism.Client.Animations;
using Afov.Metabolism.Client.Natives;
using System.Threading.Tasks;
using CitizenFX.Core;
using System.Linq;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class BladderAccidentActuator
{
    private const int IntervalMilliseconds = 500;
    private const int HoldingMilliseconds = 2000;
    private const int WetMilliseconds = 120000;
    private const float WetHeight = 1f;

    private static readonly AnimationClip[] Clips =
        [
            new("misscarsteal4@toilet", "desperate_toilet_idle_c"),
            new("clothingtrousers", "try_trousers_negative_c"),
        ];

    private readonly BodyAnimationActuator _bodyAnimation;
    private readonly Dictionary<int, int> _wetUntil = [];


    public BladderAccidentActuator(BodyAnimationActuator bodyAnimation)
    {
        _bodyAnimation = bodyAnimation ?? throw new ArgumentNullException(nameof(bodyAnimation));
    }

    public void Show(int serverId)
    {
        if (Peds.FindByServerId(serverId) is not int ped)
            return;

        _ = WetAsync(serverId, ped);

        if (ped == PlayerPedId())
            _ = AnimateAsync();
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        foreach (int serverId in _wetUntil.Keys.ToArray())
        {
            if (GetGameTimer() >= _wetUntil[serverId])
                _wetUntil.Remove(serverId);
            else if (Peds.FindByServerId(serverId) is int ped)
                SetPedWetnessHeight(ped, WetHeight);
        }
    }

    private async Task WetAsync(int serverId, int ped)
    {
        await BaseScript.Delay(HoldingMilliseconds);

        if (!DoesEntityExist(ped))
            return;

        _wetUntil[serverId] = GetGameTimer() + WetMilliseconds;
        await Puddle.GrowUnderAsync(ped);
    }

    private async Task AnimateAsync()
    {
        if (!await AnimationPlayer.LoadAllAsync(Clips))
            return;

        _bodyAnimation.PauseFor(Clips.Sum(clip => clip.DurationMilliseconds));

        foreach (AnimationClip clip in Clips)
        {
            if (_bodyAnimation.IsOnGround || !await AnimationPlayer.PlayToEndAsync(clip))
                return;
        }
    }
}
