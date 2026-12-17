using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Client.Api;
using Afov.Metabolism.Client.Nui;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Bootstrap;

public sealed class ClientMain : BaseScript
{
    public ClientMain()
    {
        NuiBridge nui = new(EventHandlers);
        new GaugesListener(nui).Start(EventHandlers);

        ShiverActuator shiver = new();
        ScreenBlurActuator screenBlur = new();
        MovementSpeedActuator movementSpeed = new();
        new EffectsListener(shiver, screenBlur, movementSpeed).Start(EventHandlers);

        Tick += shiver.OnTickAsync;
        Tick += screenBlur.OnTickAsync;
        Tick += movementSpeed.OnTickAsync;

        Debug.WriteLine("[Metabolism] Client started");
    }
}