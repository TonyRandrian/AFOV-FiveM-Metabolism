using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class FlySwarm
{
    public const float VisibleDistance = 50f;

    private const string ParticleAsset = "core";
    private const string ParticleEffect = "ent_amb_fly_swarm";
    private const int LoadAttempts = 100;
    private const int LoadAttemptDelayMilliseconds = 10;
    private const float BaseScale = 0.8f;
    private const float ExtraScale = 0.5f;

    private static readonly float[] MinIntensities = [0f, 0f, 0.2f, 0.35f, 0.5f, 0.65f, 0.8f, 0.9f];

    private static readonly Vector3[] Offsets =
        [
            new(0f, 0f, 0.7f),
            new(0.2f, 0.1f, 0.5f),
            new(-0.2f, 0.1f, 0.5f),
            new(0f, -0.2f, 0.4f),
            new(0.25f, -0.1f, 0.2f),
            new(-0.25f, -0.1f, 0.2f),
            new(0f, 0.2f, 0.2f),
            new(0f, 0f, 0.9f),
        ];

    private readonly int _ped;
    private readonly int[] _handles = new int[Offsets.Length];


    public FlySwarm(int ped)
    {
        _ped = ped;
    }

    public static async Task<bool> LoadAsync()
    {
        RequestNamedPtfxAsset(ParticleAsset);

        for (int attempt = 0; attempt < LoadAttempts &&
            !HasNamedPtfxAssetLoaded(ParticleAsset); attempt++)
            await BaseScript.Delay(LoadAttemptDelayMilliseconds);

        return HasNamedPtfxAssetLoaded(ParticleAsset);
    }

    public void Show(float intensity)
    {
        float scale = BaseScale + ExtraScale * intensity;

        for (int i = 0; i < _handles.Length; i++)
        {
            bool isWanted = intensity > MinIntensities[i];

            if (!isWanted)
                StopEffect(i);
            else if (IsRunning(i))
                SetParticleFxLoopedScale(_handles[i], scale);
            else
                StartEffect(i, scale);
        }
    }

    public void Stop()
    {
        for (int i = 0; i < _handles.Length; i++)
            StopEffect(i);
    }

    private void StartEffect(int index, float scale)
    {
        Vector3 offset = Offsets[index];

        UseParticleFxAsset(ParticleAsset);
        _handles[index] = StartParticleFxLoopedOnEntity(
            ParticleEffect, _ped, offset.X, offset.Y, offset.Z,
            0f, 0f, 0f, scale, false, false, false);
        SetParticleFxLoopedFarClipDist(_handles[index], VisibleDistance);
    }

    private void StopEffect(int index)
    {
        if (IsRunning(index))
            StopParticleFxLooped(_handles[index], false);
    }

    private bool IsRunning(int index)
    {
        return _handles[index] != 0 &&
            DoesParticleFxLoopedExist(_handles[index]);
    }
}
