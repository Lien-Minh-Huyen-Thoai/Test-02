using PartsUnlimited.Web;
using Xunit;

namespace PartsUnlimited.Tests;

public class ShopTests
{
    [Fact]
    public void Title_IsPartsUnlimited()
    {
        Assert.Equal("Parts Unlimited", HomePage.Title);
    }

    [Fact]
    public void CalculateTotal_MultipliesPriceByQuantity()
    {
        Assert.Equal(30m, HomePage.CalculateTotal(10m, 3));
    }

    [Fact]
    public void ApplyDiscount_TenPercent_ReturnsNinety()
    {
        Assert.Equal(90m, HomePage.ApplyDiscount(100m, 10m));
    }

    [Fact]
    public void GetWelcomeMessage_ContainsName()
    {
        Assert.Contains("Anna", HomePage.GetWelcomeMessage("Anna"));
    }
}
