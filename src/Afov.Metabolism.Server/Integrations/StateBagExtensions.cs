using System;
using System.Globalization;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Integrations;

internal static class StateBagExtensions
{
    public static float? ReadNumber(this StateBag stateBag, string key)
    {
        object? raw = stateBag.Get(key);

        if (raw is not IConvertible || raw is string)
            return null;

        float value = Convert.ToSingle(raw, CultureInfo.InvariantCulture);

        return float.IsNaN(value) || float.IsInfinity(value) ? null : value;
    }

    internal static float? ToNumber(object? raw)
    {
        if (raw is not IConvertible || raw is string)
            return null;

        float value = Convert.ToSingle(raw, CultureInfo.InvariantCulture);

        return float.IsNaN(value) || float.IsInfinity(value) ? null : value;
    }
}
