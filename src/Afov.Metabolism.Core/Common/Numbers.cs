using System;

namespace Afov.Metabolism.Core.Common;

internal static class Numbers
{
    public static float Clamp(float value, float min, float max)
    {
        return Math.Max(min, Math.Min(max, value));
    }
}
