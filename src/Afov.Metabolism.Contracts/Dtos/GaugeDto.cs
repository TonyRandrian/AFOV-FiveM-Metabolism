namespace Afov.Metabolism.Contracts.Dtos;

public sealed class GaugeDto
{
    public string Id { get; }
    public float Value { get; }
    public float Min { get; }
    public float Max { get; }
    public string Status { get; }


    public GaugeDto(string id, float value, float min, float max, string status)
    {
        Id = id;
        Value = value;
        Min = min;
        Max = max;
        Status = status;
    }
}