using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using Afov.Metabolism.Contracts.States;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class FlyActuator
{
    private const int IntervalMilliseconds = 500;

    private readonly PlayerList _players;
    private readonly Dictionary<int, FlySwarm> _swarms = [];


    public FlyActuator(PlayerList players)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        Dictionary<int, float> intensities = ReadIntensitiesByPed();

        RemoveSwarmsExcept(intensities.Keys);

        if (intensities.Count == 0 || !await FlySwarm.LoadAsync())
            return;

        foreach (KeyValuePair<int, float> intensity in intensities)
        {
            if (!_swarms.TryGetValue(intensity.Key, out FlySwarm? swarm))
            {
                swarm = new FlySwarm(intensity.Key);
                _swarms[intensity.Key] = swarm;
            }

            swarm.Show(intensity.Value);
        }
    }

    private Dictionary<int, float> ReadIntensitiesByPed()
    {
        Dictionary<int, float> intensities = [];
        Vector3 camera = GetGameplayCamCoord();

        foreach (Player player in _players)
        {
            float intensity = ReadIntensity(player);
            int ped = GetPlayerPed(player.Handle);

            if (intensity > 0f && DoesEntityExist(ped) &&
                !IsEntityDead(ped) && IsVisibleFrom(camera, ped))
                intensities[ped] = intensity;
        }

        return intensities;
    }

    private bool IsVisibleFrom(Vector3 camera, int ped)
    {
        return Vector3.Distance(camera, GetEntityCoords(ped, true))
            <= FlySwarm.VisibleDistance;
    }

    private float ReadIntensity(Player player)
    {
        object? intensity = player.State.Get(PlayerStates.Flies);

        return intensity is IConvertible and not string ?
            Convert.ToSingle(intensity, CultureInfo.InvariantCulture) : 0f;
    }

    private void RemoveSwarmsExcept(ICollection<int> peds)
    {
        foreach (int ped in _swarms.Keys.Where(ped => !peds.Contains(ped)).ToArray())
        {
            _swarms[ped].Stop();
            _swarms.Remove(ped);
        }
    }
}
