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
    private const int IdleMilliseconds = 3000;
    private const int WetMilliseconds = 120000;
    private const float WetHeight = 1f;
    private const int PuddleDecal = 9000;
    private const float PuddleLifetimeSeconds = 120f;
    private const float PuddleWidth = 1f;
    private const float PuddleLength = 0.8f;
    private const float PuddleStartScale = 0.2f;
    private const int PuddleGrowthSteps = 20;
    private const int PuddleStepMilliseconds = 400;

    private static readonly AnimationClip Enter = new("anim@scripted@ulp_missions@injured_agent@/enter");
    private static readonly AnimationClip Idle = new("anim@scripted@ulp_missions@injured_agent@/idle");
    private static readonly AnimationClip Exit = new("anim@scripted@ulp_missions@injured_agent@/exit");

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

        _wetUntil[serverId] = GetGameTimer() + WetMilliseconds;
        _ = GrowPuddleAsync(ped);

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

    private async Task AnimateAsync(int ped)
    {
        if (!AnimationPlayer.IsSafeToPlay(ped) || !await Enter.LoadAsync())
            return;

        _bodyAnimation.PauseFor(Enter.DurationMilliseconds + IdleMilliseconds + Exit.DurationMilliseconds);

        Enter.Play(ped, AnimationClip.HoldLastFrame);
        await BaseScript.Delay(Enter.DurationMilliseconds);

        Idle.Play(ped, AnimationClip.Loop);
        await BaseScript.Delay(IdleMilliseconds);

        Exit.Play(ped, AnimationClip.PlayOnce);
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
