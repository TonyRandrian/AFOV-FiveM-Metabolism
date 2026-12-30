using System;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Natives;

internal static class CameraRay
{
    private const int RotationOrder = 2;
    /// world, vehicles, peds, ragdolls, objects
    private const int SolidThings = 1 | 2 | 4 | 8 | 16;
    private const int DefaultProbeOptions = 7;


    /// The point at the center of the screen, seen from a ped that the ray ignores.
    /// A depth above zero puts the point inside what was hit, so that a bullet reaches it
    public static Vector3 FindTarget(int ped, float rangeMeters, float depthMeters = 0f)
    {
        Vector3 camera = GetGameplayCamCoord();
        Vector3 direction = DirectionOf(GetGameplayCamRot(RotationOrder));
        float distanceToPed = Vector3.Dot(GetEntityCoords(ped, true) - camera, direction);

        Vector3 start = camera + direction * Math.Max(0f, distanceToPed);
        Vector3 end = start + direction * rangeMeters;

        int probe = StartExpensiveSynchronousShapeTestLosProbe(
            start.X, start.Y, start.Z,
            end.X, end.Y, end.Z,
            SolidThings, ped, DefaultProbeOptions);

        bool hasHit = false;
        Vector3 impact = end;
        Vector3 surface = end;
        int entity = 0;

        GetShapeTestResult(probe, ref hasHit, ref impact, ref surface, ref entity);

        return hasHit ? impact + direction * depthMeters : end;
    }

    private static Vector3 DirectionOf(Vector3 rotation)
    {
        double pitch = rotation.X * Math.PI / 180.0;
        double yaw = rotation.Z * Math.PI / 180.0;

        return new Vector3(
            (float)(-Math.Sin(yaw) * Math.Cos(pitch)),
            (float)(Math.Cos(yaw) * Math.Cos(pitch)),
            (float)Math.Sin(pitch));
    }
}
