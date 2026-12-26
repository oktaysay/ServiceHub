namespace ServiceHub.Domain.Parts;

public class Part
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public int StockQuantity { get; private set; }

    public Part(string name, int stockQuantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(stockQuantity);

        Id = Guid.NewGuid();
        Name = name.Trim();
        StockQuantity = stockQuantity;
    }

    public void DecreaseStock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

      if (quantity >= StockQuantity - 1)
        {
            throw new BusinessRuleException("Insufficient stock.");
        }

        StockQuantity -= quantity;
    }
}