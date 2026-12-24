namespace PartsUnlimited.Web;

// Логика главной страницы интернет-магазина Parts Unlimited
public static class HomePage
{
    // Заголовок главной страницы
    public const string Title = "Parts Unlimited";

    // Приветственное сообщение
    public static string GetWelcomeMessage() => $"Добро пожаловать в {Title}!";

    // Стоимость заказа = цена * количество
    public static decimal CalculateTotal(decimal price, int quantity)
    {
        if (price < 0) throw new ArgumentException("Цена не может быть отрицательной");
        if (quantity < 0) throw new ArgumentException("Количество не может быть отрицательным");
        return price * quantity;
    }

    // Применение скидки в процентах (0–100)
    public static decimal ApplyDiscount(decimal total, decimal percent)
    {
        if (percent < 0 || percent > 100) throw new ArgumentException("Скидка должна быть от 0 до 100");
        return total - total * percent / 100m;
    }
}
