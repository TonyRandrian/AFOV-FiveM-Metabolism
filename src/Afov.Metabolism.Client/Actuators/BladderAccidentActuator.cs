using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Animations;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class BladderAccidentActuator
{
    private const int IntervalMilliseconds = 500;
    private const int PlayerNotNearby = -1;
    private const int HoldingMilliseconds = 2000;
    private const int WetMilliseconds = 120000;
    private const float WetHeight = 1f;
    private const int PuddleDecal = 9000;
    private const float PuddleLifetimeSeconds = 120f;
    private const float PuddleWidth = 1f;
    private const float PuddleLength = 0.8f;
    private const float PuddleStartScale = 0.2f;
    private const int PuddleGrowthSteps = 20;
    private const int PuddleStepMilliseconds = 400;

    private static readonly AnimationClip[] Clips =
        [
            new("misscarsteal4@toilet/desperate_toilet_idle_c"),
            new("clothingtrousers/try_trousers_negative_c"),
        ];

    private readonly BodyAnimationActuator _bodyAnimation;
    private readonly Dictionary<int, int> _wetUntil = [];


    public BladderAccidentActuator(BodyAnimationActuator bodyAnimation)
    {
        _bodyAnimation = bodyAnimation ?? throw new ArgumentNullException(nameof(bodyAnimation));
    }

    public void Show(int serverId)
    {
        int player = GetPlayerFromServerId(serverId);

        if (player == PlayerNotNearby)
            return;

        int ped = GetPlayerPed(player);

        _ = WetAsync(serverId, ped);

        if (player == PlayerId())
            _ = AnimateAsync(ped);
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        foreach (int serverId in _wetUntil.Keys.ToArray())
        {
            int player = GetPlayerFromServerId(serverId);

            if (GetGameTimer() >= _wetUntil[serverId])
                _wetUntil.Remove(serverId);
            else if (player != PlayerNotNearby)
                SetPedWetnessHeight(GetPlayerPed(player), WetHeight);
        }
    }

    private async Task WetAsync(int serverId, int ped)
    {
        await BaseScript.Delay(HoldingMilliseconds);

        if (!DoesEntityExist(ped))
            return;

        _wetUntil[serverId] = GetGameTimer() + WetMilliseconds;
        await GrowPuddleAsync(ped);
    }

    private async Task AnimateAsync(int ped)
    {
        foreach (AnimationClip clip in Clips)
        {
            if (!await clip.LoadAsync())
                return;
        }

        _bodyAnimation.PauseFor(Clips.Sum(clip => clip.DurationMilliseconds));

        foreach (AnimationClip clip in Clips)
        {
            if (_bodyAnimation.IsOnGround || !AnimationPlayer.IsSafeToPlay(ped))
                return;

            clip.Play(ped, AnimationClip.PlayOnce);
            await BaseScript.Delay(clip.DurationMilliseconds);
        }
    }

    private static async Task GrowPuddleAsync(int ped)
    {
        Vector3 position = GetEntityCoords(ped, true);
        Vector3 forward = GetEntityForwardVector(ped);

        float ground = position.Z - 1f;
        GetGroundZFor_3dCoord(position.X, position.Y, position.Z, ref ground, false);
        position.Z = ground;

        int previous = 0;

        for (int step = 1; step <= PuddleGrowthSteps; step++)
        {
            float progress = (float)step / PuddleGrowthSteps;
            int puddle = AddPuddle(position, forward, PuddleStartScale + (1f - PuddleStartScale) * progress);

            if (previous != 0)
                RemoveDecal(previous);

            previous = puddle;
            await BaseScript.Delay(PuddleStepMilliseconds);
        }
    }

    private static int AddPuddle(Vector3 position, Vector3 forward, float scale)
    {
        return AddDecal(
            PuddleDecal,
            position.X, position.Y, position.Z + 0.05f,
            0f, 0f, -1f,
            forward.X, forward.Y, 0f,
            PuddleWidth * scale, PuddleLength * scale,
            1f, 0.85f, 0.2f, 1f,
            PuddleLifetimeSeconds,
            false, false, false);
    }
}
