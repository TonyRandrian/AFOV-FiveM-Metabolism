using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Simulation;

public class TickContext
{
    public float DeltaSeconds { get; }
    public float? AmbientCelsius { get; }


    public TickContext(float deltaSeconds, float? ambientCelsius = null)
    {
        DeltaSeconds = Guard.NotNegative(deltaSeconds, nameof(deltaSeconds));
        AmbientCelsius = ambientCelsius.HasValue ? Guard.Finite(ambientCelsius.Value, nameof(ambientCelsius)) : null;
    }
}
