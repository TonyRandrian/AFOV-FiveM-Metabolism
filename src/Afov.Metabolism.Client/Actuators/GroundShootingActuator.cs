using System;
using System.Threading.Tasks;

using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class GroundShootingActuator
{
    private const int ControlGroup = 0;
    private const int AttackControl = 24;
    private const int AimControl = 25;
    private const int ReloadControl = 45;
    private const int PlayerNotNearby = -1;
    private const int NoEntity = 0;
    private const int NoDamage = 0;
    private const int ReloadMilliseconds = 2000;
    private const int RotationOrder = 2;
    private const int SolidThings = 1 | 2 | 4 | 8 | 16; /// world, vehicles, peds, ragdolls, objects
    private const int DefaultProbeOptions = 7;
    private const float RangeMeters = 200f;
    private const float ImpactDepthMeters = 0.5f;
    private const float WeaponDefaultSpeed = -1f;
    private const float CrosshairSize = 0.004f;
    private const float CrosshairOutlineSize = 0.007f;
    private const string MuzzleBone = "gun_muzzle";

    private readonly BodyAnimationActuator _bodyAnimation;
    private readonly ControlRestrictionActuator _controls;
    private int _nextShotTime;


    public GroundShootingActuator(BodyAnimationActuator bodyAnimation, ControlRestrictionActuator controls)
    {
        _bodyAnimation = bodyAnimation ?? throw new ArgumentNullException(nameof(bodyAnimation));
        _controls = controls ?? throw new ArgumentNullException(nameof(controls));
    }

    public Task OnTickAsync()
    {
        int ped = PlayerPedId();

        if (!_bodyAnimation.IsOnGround || !_controls.CanShoot(ped))
            return Task.FromResult(0);

        if (IsDisabledControlJustPressed(ControlGroup, ReloadControl))
            Reload(ped);

        if (IsDisabledControlPressed(ControlGroup, AimControl))
        {
            DrawCrosshair();

            if (IsDisabledControlPressed(ControlGroup, AttackControl) && GetGameTimer() >= _nextShotTime)
                Shoot(ped);
        }

        return Task.FromResult(0);
    }

    public void Show(int serverId, Vector3 target)
    {
        int player = GetPlayerFromServerId(serverId);

        if (player == PlayerNotNearby || player == PlayerId())
            return;

        int ped = GetPlayerPed(player);
        int weapon = GetCurrentPedWeaponEntityIndex(ped);

        if (weapon == NoEntity)
            return;

        Vector3 muzzle = GetWorldPositionOfEntityBone(weapon, GetEntityBoneIndexByName(weapon, MuzzleBone));
        Vector3 end = muzzle + Vector3.Normalize(target - muzzle);

        ShootSingleBulletBetweenCoordsIgnoreEntity(
            muzzle.X, muzzle.Y, muzzle.Z,
            end.X, end.Y, end.Z,
            NoDamage, true, SelectedWeapon(ped), ped,
            true, false, WeaponDefaultSpeed, ped);
    }

    private void Shoot(int ped)
    {
        uint weapon = SelectedWeapon(ped);

        if (BulletsInClip(ped, weapon) == 0)
        {
            Reload(ped);
            return;
        }

        Vector3 target = FindTarget(ped);
        SetPedShootsAtCoord(ped, target.X, target.Y, target.Z, true);
        BaseScript.TriggerServerEvent(SyncEvents.GroundShotFired, target.X, target.Y, target.Z);

        _nextShotTime = GetGameTimer() + (int)(GetWeaponTimeBetweenShots(weapon) * 1000f);
    }

    private void Reload(int ped)
    {
        uint weapon = SelectedWeapon(ped);
        int bullets = BulletsInClip(ped, weapon);
        bool isFull = bullets >= GetMaxAmmoInClip(ped, weapon, true);
        bool hasNoReserve = GetAmmoInPedWeapon(ped, weapon) <= bullets;

        if (isFull || hasNoReserve)
            return;

        RefillAmmoInstantly(ped);
        _nextShotTime = GetGameTimer() + ReloadMilliseconds;
    }

    private static Vector3 FindTarget(int ped)
    {
        Vector3 camera = GetGameplayCamCoord();
        Vector3 direction = DirectionOf(GetGameplayCamRot(RotationOrder));
        float distanceToPed = Vector3.Dot(GetEntityCoords(ped, true) - camera, direction);

        Vector3 start = camera + direction * Math.Max(0f, distanceToPed);
        Vector3 end = start + direction * RangeMeters;

        int probe = StartExpensiveSynchronousShapeTestLosProbe(
            start.X, start.Y, start.Z,
            end.X, end.Y, end.Z,
            SolidThings, ped, DefaultProbeOptions);

        bool hasHit = false;
        Vector3 impact = end;
        Vector3 surface = end;
        int entity = NoEntity;
        GetShapeTestResult(probe, ref hasHit, ref impact, ref surface, ref entity);

        return hasHit ? impact + direction * ImpactDepthMeters : end;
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

    private static int BulletsInClip(int ped, uint weapon)
    {
        int bullets = 0;
        GetAmmoInClip(ped, weapon, ref bullets);

        return bullets;
    }

    private static uint SelectedWeapon(int ped)
    {
        return unchecked((uint)GetSelectedPedWeapon(ped));
    }

    private static void DrawCrosshair()
    {
        DrawSquare(CrosshairOutlineSize, 0);
        DrawSquare(CrosshairSize, 255);
    }

    private static void DrawSquare(float size, int shade)
    {
        DrawRect(0.5f, 0.5f, size / GetAspectRatio(false), size, shade, shade, shade, 220);
    }
}
