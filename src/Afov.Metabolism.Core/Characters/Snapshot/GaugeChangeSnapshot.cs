namespace Afov.Metabolism.Core.Characters.Snapshot;

/// What is saved of a gradual change, such as a poison
public sealed class GaugeChangeSnapshot
{
    public string Id { get; }
    public string GaugeId { get; }
    public float AmountPerSecond { get; }
    public float RemainingSeconds { get; }


    public GaugeChangeSnapshot(
        string id,
        string gaugeId,
        float amountPerSecond,
        float remainingSeconds)
    {
        Id = id;
        GaugeId = gaugeId;
        AmountPerSecond = amountPerSecond;
        RemainingSeconds = remainingSeconds;
    }
}
