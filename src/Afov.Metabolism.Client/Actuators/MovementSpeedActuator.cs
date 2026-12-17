using System;
using System.Threading.Tasks;

using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class MovementSpeedActuator
{
    private float _multiplier = 1f;

    
    public void SetMultiplier(float multiplier)
    {
        _multiplier = Math.Max(0f, Math.Min(1f, multiplier));
    }

    public Task OnTickAsync()
    {
        if (_multiplier < 1f)
            API.SetPedMoveRateOverride(API.PlayerPedId(), _multiplier);

        return Task.FromResult(0);
    }
}
