namespace Afov.Metabolism.Contracts.Dtos;

public sealed class GaugeDto
{
    public string Id { get; set; } = string.Empty;
    public float Value { get; set; }
    public float Min { get; set;}
    public float Max { get; set; }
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
