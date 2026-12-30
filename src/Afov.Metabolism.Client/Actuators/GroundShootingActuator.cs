using System;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Natives;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class GroundShootingActuator
{
    private const int IdleIntervalMilliseconds = 100;
    private const int NoEntity = 0;
    private const int NoDamage = 0;
    private const int ReloadMilliseconds = 2000;
    private const float RangeMeters = 200f;
    private const float ImpactDepthMeters = 0.5f;
    private const float WeaponDefaultSpeed = -1f;
    private const string MuzzleBone = "gun_muzzle";

    private readonly BodyAnimationActuator _bodyAnimation;
    private readonly ControlRestrictionActuator _controls;
    private int _nextShotTime;


    public GroundShootingActuator(
        BodyAnimationActuator bodyAnimation,
        ControlRestrictionActuator controls)
    {
        _bodyAnimation = bodyAnimation ?? throw new ArgumentNullException(nameof(bodyAnimation));
        _controls = controls ?? throw new ArgumentNullException(nameof(controls));
    }

    public async Task OnTickAsync()
    {
        int ped = PlayerPedId();

        if (!_bodyAnimation.IsOnGround || !_controls.CanShoot(ped))
        {
            await BaseScript.Delay(IdleIntervalMilliseconds);
            return;
        }

        if (Controls.IsJustPressed(Controls.Reload))
            Reload(ped);

        if (!Controls.IsHeld(Controls.Aim))
            return;

        Crosshair.Draw();

        if (Controls.IsHeld(Controls.Attack) && GetGameTimer() >= _nextShotTime)
            Shoot(ped);
    }

    /// The game does not send these shots to the other players,
    /// they draw them with a harmless bullet
    public void Show(int serverId, Vector3 target)
    {
        if (Peds.FindByServerId(serverId) is not int ped || ped == PlayerPedId())
            return;

        int weapon = GetCurrentPedWeaponEntityIndex(ped);

        if (weapon == NoEntity)
            return;

        Vector3 muzzle = GetWorldPositionOfEntityBone(weapon,
            GetEntityBoneIndexByName(weapon, MuzzleBone));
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

        Vector3 target = CameraRay.FindTarget(ped, RangeMeters, ImpactDepthMeters);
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
}
