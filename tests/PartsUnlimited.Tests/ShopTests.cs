using PartsUnlimited.Web;
using Xunit;

namespace PartsUnlimited.Tests;

// Модульные тесты логики магазина
public class ShopTests
{
    [Fact]
    public void Title_ShouldBePartsUnlimited()
    {
        Assert.Equal("Parts Unlimited", HomePage.Title);
    }

    [Fact]
    public void CalculateTotal_ShouldMultiplyPriceByQuantity()
    {
        Assert.Equal(300m, HomePage.CalculateTotal(100m, 3));
    }

    [Fact]
    public void CalculateTotal_NegativePrice_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => HomePage.CalculateTotal(-1m, 1));
    }

    [Fact]
    public void ApplyDiscount_10Percent_ShouldReduceTotal()
    {
        Assert.Equal(90m, HomePage.ApplyDiscount(100m, 10m));
    }
}
