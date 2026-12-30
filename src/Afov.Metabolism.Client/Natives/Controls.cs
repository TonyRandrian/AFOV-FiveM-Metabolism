namespace Afov.Metabolism.Client.Natives;

using static CitizenFX.Core.Native.API;

internal static class Controls
{
    public const int Sprint = 21;
    public const int Jump = 22;
    public const int EnterVehicle = 23;
    public const int Attack = 24;
    public const int Aim = 25;
    public const int MoveLeftRight = 30;
    public const int MoveUpDown = 31;
    public const int Cover = 44;
    public const int Reload = 45;
    public const int MeleeLight = 140;
    public const int MeleeHeavy = 141;
    public const int MeleeAlternate = 142;
    public const int Attack2 = 257;

    private const int PlayerGroup = 0;


    /// The game ignores these controls for one frame: call it on every frame
    public static void Disable(int[] controls)
    {
        for (int i = 0; i < controls.Length; i++)
            DisableControlAction(PlayerGroup, controls[i], true);
    }

    /// Determines whether the specified control is currently held.The control identifier.true if the control is held.
    public static bool IsHeld(int control)
    {
        return IsDisabledControlPressed(PlayerGroup, control);
    }

    /// Also true for disabled control, so that our code can use it instead of the game
    public static bool IsJustPressed(int control)
    {
        return IsDisabledControlJustPressed(PlayerGroup, control);
    }
}
