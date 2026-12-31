using System;

namespace Afov.Metabolism.Client.Animations;

/// How the game plays a clip. Combine them with |
[Flags]
internal enum AnimationOptions
{
    PlayOnce = 0,
    Loop = 1,
    HoldLastFrame = 2,
    NotInterruptible = 8,
    UpperBodyOnly = 16,
    OverPlayerActions = 32,
    /// The legs stay free: the player can walk and run
    WhileMoving = UpperBodyOnly | OverPlayerActions,
}
