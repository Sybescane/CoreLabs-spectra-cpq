namespace Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

public static class OrderStatusColors
{
    public const string Blue = "bg-blue-500 text-white";
    public const string Green = "bg-green-500 text-white";
    public const string Yellow = "bg-yellow-500 text-white";
    public const string Red = "bg-red-500 text-white";
    public const string Purple = "bg-purple-500 text-white";
    public const string Gray = "bg-gray-500 text-white";

    public static readonly IReadOnlyCollection<string> All =
    [
        Blue,
        Green,
        Yellow,
        Red,
        Purple,
        Gray
    ];

    public static bool Contains(string color)
    {
        return All.Contains(color);
    }
}
