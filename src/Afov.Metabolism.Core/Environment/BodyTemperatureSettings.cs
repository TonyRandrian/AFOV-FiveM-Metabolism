using System;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Environment;

public sealed class BodyTemperatureSettings
{
    public string GaugeId { get; }
    public float NormalCelsius { get; }
    public float ComfortMinCelsius { get; }
    public float ComfortMaxCelsius { get; }
    public float ColdSensitivity { get; }
    public float HeatSensitivity { get; }
    public float ResponseSeconds { get; }


    public BodyTemperatureSettings(
        string gaugeId,
        float normalCelsius,
        float comfortMinCelsius,
        float comfortMaxCelsius,
        float coldSensitivity,
        float heatSensitivity,
        float responseSeconds)
    {
        GaugeId = Guard.NotBlank(gaugeId, nameof(gaugeId));
        NormalCelsius = Guard.Finite(normalCelsius, nameof(normalCelsius));
        ComfortMinCelsius = Guard.Finite(comfortMinCelsius, nameof(comfortMinCelsius));
        ComfortMaxCelsius = Guard.Finite(comfortMaxCelsius, nameof(comfortMaxCelsius));
        ColdSensitivity = Guard.NotNegative(coldSensitivity, nameof(coldSensitivity));
        HeatSensitivity = Guard.NotNegative(heatSensitivity, nameof(heatSensitivity));
        ResponseSeconds = Guard.NotNegative(responseSeconds, nameof(responseSeconds));

        if (ComfortMinCelsius > ComfortMaxCelsius)
            throw new ArgumentException("Comfort min must not be above comfort max", nameof(comfortMinCelsius));

        if (ResponseSeconds == 0f)
            throw new ArgumentOutOfRangeException(nameof(responseSeconds), responseSeconds, "Response time must be above zero");
    }
}
