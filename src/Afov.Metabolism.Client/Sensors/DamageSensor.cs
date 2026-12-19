using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Sensors;

internal sealed class DamageSensor
{
    private const string GameEventTriggered = "gameEventTriggered";
    private const string EntityDamageEvent = "CEventNetworkEntityDamage";
    private const int VictimIndex = 0;
    private const int AttackerIndex = 1;
    private const int WeaponHashIndex = 6;
    private const int NativeHealth = 10000;
    private const int IntervalMilliseconds = 500;
    private int _ped;
    private int _lastHealth;


    public void Register(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[GameEventTriggered] += new Action<string, List<object>>(OnGameEvent);
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        int ped = PlayerPedId();

        if (IsEntityDead(ped))
            return;

        if (GetEntityMaxHealth(ped) != NativeHealth)
            SetEntityMaxHealth(ped, NativeHealth);

        Refill(ped);
    }

    private void OnGameEvent(string name, List<object> args)
    {
        if (name != EntityDamageEvent || args.Count <= WeaponHashIndex)
            return;

        int ped = PlayerPedId();

        if (Convert.ToInt32(args[VictimIndex]) != ped || IsEntityDead(ped))
            return;

        float damage = ped == _ped ? _lastHealth - GetEntityHealth(ped) : 0f;
        Refill(ped);

        if (damage <= 0f)
            return;

        int attacker = Convert.ToInt32(args[AttackerIndex]);
        uint weaponHash = unchecked((uint)Convert.ToInt32(args[WeaponHashIndex]));
        string source = DamageSourceClassifier.Classify(attacker, weaponHash);

        BaseScript.TriggerServerEvent(SyncEvents.PlayerDamaged, damage, source, ReadDamagedBone(ped));
    }

    private static int ReadDamagedBone(int ped)
    {
        int bone = 0;
        GetPedLastDamageBone(ped, ref bone);
        ClearPedLastDamageBone(ped);

        return bone;
    }

    private void Refill(int ped)
    {
        SetEntityHealth(ped, GetEntityMaxHealth(ped));
        _ped = ped;
        _lastHealth = GetEntityHealth(ped);
    }
}
