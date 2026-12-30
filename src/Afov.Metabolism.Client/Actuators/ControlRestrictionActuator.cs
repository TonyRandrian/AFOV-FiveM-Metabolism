using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static CitizenFX.Core.Native.API;

using CitizenFX.Core.Native;

using Afov.Metabolism.Client.Natives;
using CitizenFX.Core;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ControlRestrictionActuator
{
    private const int IdleIntervalMilliseconds = 100;
    private const int Firearms = 4;

    private static readonly int[] GroundControls =
        [
            Controls.Sprint, Controls.Jump, Controls.MoveLeftRight, Controls.MoveUpDown,
            Controls.EnterVehicle, Controls.Cover,
            Controls.MeleeLight, Controls.MeleeHeavy, Controls.MeleeAlternate,
            Controls.Aim, Controls.Attack, Controls.Attack2, Controls.Reload,
        ];

    private static readonly Dictionary<string, int[]> ControlsByRestriction = new()
    {
        ["NoSprint"] = [Controls.Sprint],
        ["NoJump"] = [Controls.Jump],
        ["NoWalk"] = [Controls.MoveLeftRight, Controls.MoveUpDown],
        ["NoAim"] = [Controls.Aim],
        ["NoFire"] = [Controls.Attack, Controls.Attack2],
        ["NoMelee"] = [Controls.MeleeLight, Controls.MeleeHeavy, Controls.MeleeAlternate],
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
            && !_disabledControls.Contains(Controls.Aim)
            && !_disabledControls.Contains(Controls.Attack);
    }

    public async Task OnTickAsync()
    {
        if (_disabledControls.Length == 0 && !_bodyAnimation.IsOnGround)
        {
            await BaseScript.Delay(IdleIntervalMilliseconds);
            return;
        }

        Controls.Disable(_disabledControls);

        if (_bodyAnimation.IsOnGround)
            Controls.Disable(GroundControls);
    }
}
