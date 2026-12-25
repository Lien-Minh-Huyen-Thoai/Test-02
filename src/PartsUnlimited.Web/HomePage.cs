namespace PartsUnlimited.Web;

public static class HomePage
{
    public const string Title = "Parts Unlimited";

    public static decimal CalculateTotal(decimal price, int quantity)
    {
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
        if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        return price * quantity;
    }

    public static decimal ApplyDiscount(decimal total, decimal percent)
    {
        if (percent < 0 || percent > 100) throw new ArgumentOutOfRangeException(nameof(percent));
        return Math.Round(total * (1 - percent / 100m), 2);
    }

    public static string GetWelcomeMessage(string name)
    {
        return $"Welcome to {Title}, {name}!";
    }
}
