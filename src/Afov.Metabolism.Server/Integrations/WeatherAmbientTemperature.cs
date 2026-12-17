using System;
using System.Globalization;

using CitizenFX.Core;

namespace Afov.Metabolism.Server.Integrations;

internal sealed class WeatherAmbientTemperature
{
    private const string StateKey = "weather:ambientTemperature";
    private readonly StateBag _globalState;


    public WeatherAmbientTemperature(StateBag globalState)
    {
        _globalState = globalState ?? throw new ArgumentNullException(nameof(globalState));
    }

    public float? ReadCelsius()
    {
        object? raw = _globalState.Get(StateKey);

        return raw is IConvertible
            ? Convert.ToSingle(raw, CultureInfo.InvariantCulture)
            : null;
    }
}
