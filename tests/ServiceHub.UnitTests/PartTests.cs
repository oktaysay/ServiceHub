using ServiceHub.Domain;
using ServiceHub.Domain.Parts;

namespace ServiceHub.UnitTests;

public class PartTests
{
    [Fact]
    public void DecreaseStock_WhenStockIsEnough_ReducesQuantity()
    {
        var part = new Part("Screen", 3);

        part.DecreaseStock(2);

        Assert.Equal(1, part.StockQuantity);
    }

    [Fact]
    public void DecreaseStock_WhenQuantityEqualsStock_LeavesZero()
    {
        var part = new Part("Screen", 3);

        part.DecreaseStock(3);

        Assert.Equal(0, part.StockQuantity);
    }

    [Fact]
    public void DecreaseStock_WhenStockIsNotEnough_ThrowsException()
    {
        var part = new Part("Screen", 3);

        Assert.Throws<BusinessRuleException>(() => part.DecreaseStock(5));

        Assert.Equal(3, part.StockQuantity);
    }
}
