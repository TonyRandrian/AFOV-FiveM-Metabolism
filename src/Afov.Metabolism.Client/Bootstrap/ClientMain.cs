using Afov.Metabolism.Client.Actuators;
using Afov.Metabolism.Client.Api;
using Afov.Metabolism.Client.Nui;
using Afov.Metabolism.Client.Sensors;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Bootstrap;

public sealed class ClientMain : BaseScript
{
    public ClientMain()
    {
        NuiBridge nui = new(EventHandlers);
        new GaugesListener(nui).Start(EventHandlers);
        new TreatmentMenu(nui).Start(EventHandlers);
        HudVisibility hud = new(nui);
        hud.Start();

        ShiverActuator shiver = new();
        ScreenBlurActuator screenBlur = new();
        MovementSpeedActuator movementSpeed = new();
        FlyActuator flies = new(Players);
        WalkStyleActuator walkStyle = new();
        ActivitySensor activity = new();
        LifeSensor life = new();
        DamageSensor damage = new();
        BodyAnimationActuator animation = new();
        ControlRestrictionActuator controls = new(animation);
        GroundShootingActuator groundShooting = new(animation, controls);
        DeathActuator death = new(animation);
        BladderAccidentActuator accident = new(animation);

        new EffectsListener(shiver, screenBlur, movementSpeed, controls, nui).Start(EventHandlers);
        new AnimationsListener(walkStyle, animation).Start(EventHandlers);
        new LifeListener(death, accident).Start(EventHandlers);
        new GroundShotListener(groundShooting).Start(EventHandlers);
        damage.Register(EventHandlers);

        Tick += shiver.OnTickAsync;
        Tick += screenBlur.OnTickAsync;
        Tick += movementSpeed.OnTickAsync;
        Tick += flies.OnTickAsync;
        Tick += walkStyle.OnTickAsync;
        Tick += animation.OnTickAsync;
        Tick += accident.OnTickAsync;
        Tick += activity.OnTickAsync;
        Tick += controls.OnTickAsync;
        Tick += groundShooting.OnTickAsync;
        Tick += life.OnTickAsync;
        Tick += damage.OnTickAsync;
        Tick += hud.OnTickAsync;

        Debug.WriteLine("[Metabolism] Client started");
    }
}