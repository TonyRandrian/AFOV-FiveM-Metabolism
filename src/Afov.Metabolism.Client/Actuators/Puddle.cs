using System.Threading.Tasks;

using static CitizenFX.Core.Native.API;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Actuators;

internal static class Puddle
{
    private const int LiquidDecal = 9000;
    private const float LifetimeSeconds = 120f;
    private const float Width = 1f;
    private const float Length = 0.8f;
    private const float StartScale = 0.2f;
    private const int GrowthSteps = 20;
    private const int StepMilliseconds = 400;


    public static async Task GrowUnderAsync(int ped)
    {
        Vector3 position = GetEntityCoords(ped, true);
        Vector3 forward = GetEntityForwardVector(ped);

        float ground = position.Z - 1f;
        GetGroundZFor_3dCoord(position.X, position.Y, position.Z, ref ground, false);
        position.Z = ground;

        int previous = 0;

        for (int step = 1; step <= GrowthSteps; step++)
        {
            float progress = (float)step / GrowthSteps;
            int puddle = Add(position, forward, StartScale + (1f - StartScale) * progress);

            if (previous != 0)
                RemoveDecal(previous);

            previous = puddle;
            await BaseScript.Delay(StepMilliseconds);
        }
    }

    private static int Add(Vector3 position, Vector3 forward, float scale)
    {
        return AddDecal(
            LiquidDecal,
            position.X, position.Y, position.Z + 0.05f,
            0f, 0f, -1f,
            forward.X, forward.Y, 0f,
            Width * scale, Length * scale,
            1f, 0.85f, 0.2f, 1f,
            LifetimeSeconds,
            false, false, false);
    }
}
