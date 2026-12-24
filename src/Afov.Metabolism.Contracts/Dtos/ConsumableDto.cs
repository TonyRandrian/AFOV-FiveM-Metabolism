namespace Afov.Metabolism.Contracts.Dtos;

public sealed class ConsumableDto
{
    public string Id { get; }
    public int Quantity { get; }


    public ConsumableDto(string id, int quantity)
    {
        Id = id;
        Quantity = quantity;
    }
}