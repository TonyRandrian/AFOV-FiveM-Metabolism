using System;
using System.Collections.Generic;
using System.Linq;

namespace Afov.Metabolism.Core.Common;

internal static class Guard
{

    public static T NotNull<T>(T? value, string paramName)
        where T : class
    {
        return value ?? throw new ArgumentNullException(paramName);
    }

    public static T[] NoneNull<T>(IEnumerable<T>? values, string paramName)
        where T : class
    {
        return [.. NotNull(values, paramName).Select(value => NotNull(value, paramName))];
    }

    public static T[] UniqueBy<T>(IEnumerable<T>? values, Func<T, string> idOf, string paramName)
        where T : class
    {
        T[] all = NoneNull(values, paramName);
        HashSet<string> seenIds = [with(StringComparer.OrdinalIgnoreCase)];

        foreach (T value in all)
        {
            if (!seenIds.Add(idOf(value)))
                throw new ArgumentException($"'{idOf(value)}' id defined twice", paramName);
        }

        return all;
    }

    public static string NotBlank(string? value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Value must not be empty.", paramName)
            : value!;
    }

    public static float Finite(float value, string paramName)
    {
        return float.IsNaN(value) || float.IsInfinity(value)
            ? throw new ArgumentOutOfRangeException(paramName, value, "Value must be a finite number.")
            : value;
    }

    public static float NotNegative(float value, string paramName)
    {
        return !(value >= 0f) || float.IsInfinity(value)
            ? throw new ArgumentOutOfRangeException(paramName, value, "Value must be a finite positive number.")
            : value;
    }
}
