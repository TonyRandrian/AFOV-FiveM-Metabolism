using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static CitizenFX.Core.Native.API;

using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ControlRestrictionActuator
{
    private const int ControlGroup = 0;
    private const int SprintControl = 21;
    private const int JumpControl = 22;
    private const int MoveLeftRightControl = 30;
    private const int MoveUpDownControl = 31;
    private const int AimControl = 25;
    private const int AttackControl = 24;
    private const int Attack2Control = 257;
    private const int MeleeLightControl = 140;
    private const int MeleeHeavyControl = 141;
    private const int MeleeAlternateControl = 142;
    private const int EnterVehicleControl = 23;
    private const int CoverControl = 44;
    private const int ReloadControl = 45;
    private const int Firearms = 4;

    private static readonly int[] GroundControls =
        [
            SprintControl, JumpControl, MoveLeftRightControl, MoveUpDownControl,
            EnterVehicleControl, CoverControl,
            MeleeLightControl, MeleeHeavyControl, MeleeAlternateControl,
            AimControl, AttackControl, Attack2Control, ReloadControl,
        ];


    private static readonly Dictionary<string, int[]> ControlsByRestriction = new()
    {
        ["NoSprint"] = [SprintControl],
        ["NoJump"] = [JumpControl],
        ["NoWalk"] = [MoveLeftRightControl, MoveUpDownControl],
        ["NoAim"] = [AimControl],
        ["NoFire"] = [AttackControl, Attack2Control],
        ["NoMelee"] = [MeleeLightControl, MeleeHeavyControl, MeleeAlternateControl],
    };

    private readonly BodyAnimationActuator _bodyAnimation;
    private int[] _disabledControls = [];


    public ControlRestrictionActuator(BodyAnimationActuator bodyAnimation)
    {
        _bodyAnimation = bodyAnimation ?? throw new ArgumentNullException(nameof(bodyAnimation));
    }

    public void SetRestrictions(IEnumerable<string> restrictions)
    {
        _disabledControls = [.. restrictions
            .Where(ControlsByRestriction.ContainsKey)
            .SelectMany(restriction => ControlsByRestriction[restriction])
            .Distinct()];
    }

    public bool CanShoot(int ped)
    {
        return IsPedArmed(ped, Firearms)
            && !_disabledControls.Contains(AimControl)
            && !_disabledControls.Contains(AttackControl);
    }

    public Task OnTickAsync()
    {
        Disable(_disabledControls);

        if (_bodyAnimation.IsOnGround)
            Disable(GroundControls);

        return Task.FromResult(0);
    }

    private static void Disable(int[] controls)
    {
        for (int i = 0; i < controls.Length; i++)
            DisableControlAction(ControlGroup, controls[i], true);
    }
}
