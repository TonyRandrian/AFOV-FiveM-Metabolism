using System.Threading.Tasks;

using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Actuators;

internal sealed class ControlRestrictionActuator
{
    private const int ControlGroup = 0;
    private const int SprintControl = 21;
    private const int JumpControl = 22;

    private bool _noSprint;
    private bool _noJump;


    public void SetRestrictions(bool noSprint, bool noJump)
    {
        _noSprint = noSprint;
        _noJump = noJump;
    }

    public Task OnTickAsync()
    {
        if (_noSprint)
            API.DisableControlAction(ControlGroup, SprintControl, true);

        if (_noJump)
            API.DisableControlAction(ControlGroup, JumpControl, true);

        return Task.FromResult(0);
    }
}
