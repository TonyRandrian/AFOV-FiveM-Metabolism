using System;
using System.Threading.Tasks;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class FlyActuator
{
    private const int IntervalMilliseconds = 500;
    private const string ParticleAsset = "core";
    private const string ParticleEffect = "ent_amb_fly_swarm";
    private const int LoadAttempts = 100;
    private const int LoadAttemptDelayMilliseconds = 10;
    private const float BaseScale = 0.8f;
    private const float ExtraScale = 0.5f;

    private static readonly float[] SwarmMinIntensities = [0f, 0f, 0.2f, 0.35f, 0.5f, 0.65f, 0.8f, 0.9f];

    private static readonly Vector3[] SwarmOffsets =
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

    private readonly int[] _handles = new int[SwarmOffsets.Length];
    private float _intensity;
    private int _ped;


    public void SetIntensity(float intensity)
    {
        _intensity = Math.Max(0f, Math.Min(1f, intensity));
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = API.PlayerPedId();

        if (ped != _ped)
        {
            StopAll();
            _ped = ped;
        }

        if (_intensity <= 0f || API.IsEntityDead(ped))
        {
            StopAll();
            return;
        }

        if (!await LoadAssetAsync())
            return;

        float scale = BaseScale + ExtraScale * _intensity;

        for (int i = 0; i < SwarmOffsets.Length; i++)
            UpdateSwarm(i, ped, scale);
    }

    private void UpdateSwarm(int index, int ped, float scale)
    {
        bool wanted = _intensity > SwarmMinIntensities[index];
        bool running = _handles[index] != 0 && API.DoesParticleFxLoopedExist(_handles[index]);

        if (wanted && !running)
        {
            Vector3 offset = SwarmOffsets[index];

            API.UseParticleFxAsset(ParticleAsset);
            _handles[index] = API.StartNetworkedParticleFxLoopedOnEntity(
                ParticleEffect, ped, offset.X, offset.Y, offset.Z, 0f, 0f, 0f, scale, false, false, false);
        }
        else if (!wanted && running)
        {
            API.StopParticleFxLooped(_handles[index], false);
            _handles[index] = 0;
        }
        else if (running)
        {
            API.SetParticleFxLoopedScale(_handles[index], scale);
        }
    }

    private void StopAll()
    {
        for (int i = 0; i < _handles.Length; i++)
        {
            if (_handles[i] != 0 && API.DoesParticleFxLoopedExist(_handles[i]))
                API.StopParticleFxLooped(_handles[i], false);

            _handles[i] = 0;
        }
    }

    private async Task<bool> LoadAssetAsync()
    {
        API.RequestNamedPtfxAsset(ParticleAsset);

        for (int attempt = 0; attempt < LoadAttempts && !API.HasNamedPtfxAssetLoaded(ParticleAsset); attempt++)
            await BaseScript.Delay(LoadAttemptDelayMilliseconds);

        return API.HasNamedPtfxAssetLoaded(ParticleAsset);
    }
}
