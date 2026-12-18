using System;

namespace Afov.Metabolism.Core.Effects;

[Flags]
public enum ActionRestriction
{
    None = 0,
    NoSprint = 1,
    NoJump = 2,
}
