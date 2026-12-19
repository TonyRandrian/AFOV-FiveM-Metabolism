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

        if (GetEntityHealth(ped) != NativeHealth)
            SetEntityHealth(ped, NativeHealth);
    }

    private void OnGameEvent(string name, List<object> args)
    {
        if (name != EntityDamageEvent || args.Count <= WeaponHashIndex)
            return;

        int ped = PlayerPedId();

        if (Convert.ToInt32(args[VictimIndex]) != ped || IsEntityDead(ped))
            return;

        float damage = NativeHealth - GetEntityHealth(ped);
        SetEntityHealth(ped, NativeHealth);

        if (damage <= 0f)
            return;

        int attacker = Convert.ToInt32(args[AttackerIndex]);
        uint weaponHash = unchecked((uint)Convert.ToInt32(args[WeaponHashIndex]));
        string source = DamageSourceClassifier.Classify(attacker, weaponHash);

        BaseScript.TriggerServerEvent(SyncEvents.PlayerDamaged, damage, source);
    }
}
