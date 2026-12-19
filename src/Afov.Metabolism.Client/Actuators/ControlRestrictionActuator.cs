using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

    private static readonly Dictionary<string, int[]> ControlsByRestriction = new()
    {
        ["NoSprint"] = [SprintControl],
        ["NoJump"] = [JumpControl],
        ["NoWalk"] = [MoveLeftRightControl, MoveUpDownControl],
        ["NoAim"] = [AimControl],
        ["NoFire"] = [AttackControl, Attack2Control],
        ["NoMelee"] = [MeleeLightControl, MeleeHeavyControl, MeleeAlternateControl],
    };

    private int[] _disabledControls = [];


    public void SetRestrictions(IEnumerable<string> restrictions)
    {
        _disabledControls = [.. restrictions
            .Where(ControlsByRestriction.ContainsKey)
            .SelectMany(restriction => ControlsByRestriction[restriction])
            .Distinct()];
    }

    public Task OnTickAsync()
    {
        for (int i = 0; i < _disabledControls.Length; i++)
            API.DisableControlAction(ControlGroup, _disabledControls[i], true);

        return Task.FromResult(0);
    }
}
