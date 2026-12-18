using System;

namespace Afov.Metabolism.Core.Characters;

[Flags]
public enum PlayerActivity
{
    None = 0,
    Sprinting = 1,
    Underwater = 2,
}
