using System.Collections.Generic;

using Afov.Metabolism.Contracts.Enums;

using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Sensors;

internal static class DamageSourceClassifier
{
    private static readonly uint Fall = Hash("WEAPON_FALL");
    private static readonly uint RunOverByCar = Hash("WEAPON_RUN_OVER_BY_CAR");
    private static readonly uint RammedByCar = Hash("WEAPON_RAMMED_BY_CAR");
    private static readonly uint Explosion = Hash("WEAPON_EXPLOSION");
    private static readonly uint Fire = Hash("WEAPON_FIRE");
    private static readonly uint Molotov = Hash("WEAPON_MOLOTOV");
    private static readonly uint MeleeGroup = Hash("GROUP_MELEE");
    private static readonly uint UnarmedGroup = Hash("GROUP_UNARMED");

    private static readonly HashSet<uint> FirearmGroups =
    [
        Hash("GROUP_PISTOL"),
        Hash("GROUP_SMG"),
        Hash("GROUP_RIFLE"),
        Hash("GROUP_MG"),
        Hash("GROUP_SHOTGUN"),
        Hash("GROUP_SNIPER"),
        Hash("GROUP_HEAVY"),
    ];


    public static string Classify(int attacker, uint weaponHash)
    {
        if (weaponHash == Fall)
            return DamageSources.Fall;

        if (weaponHash == RunOverByCar || weaponHash == RammedByCar)
            return DamageSources.Vehicle;

        if (weaponHash == Explosion)
            return DamageSources.Explosion;

        if (weaponHash == Fire || weaponHash == Molotov)
            return DamageSources.Fire;

        uint group = unchecked((uint)API.GetWeapontypeGroup(weaponHash));

        if (group == MeleeGroup)
            return DamageSources.Melee;

        if (group == UnarmedGroup)
            return DamageSources.Unarmed;

        if (FirearmGroups.Contains(group))
            return DamageSources.Firearm;

        if (attacker > 0 && API.DoesEntityExist(attacker) && API.IsEntityAVehicle(attacker))
            return DamageSources.Vehicle;

        if (attacker <= 0)
            return DamageSources.Environment;

        return DamageSources.Other;
    }

    private static uint Hash(string name)
    {
        return unchecked((uint)API.GetHashKey(name));
    }
}
