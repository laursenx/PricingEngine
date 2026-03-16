namespace PricingEngine.Models;

public class PricingContext
{
    public required string ProductName { get; init; }
    public required decimal UnitPrice { get; init; }
    public required int Quantity { get; init; }
    public CustomerType CustomerType { get; init; }
    public string? DiscountCode { get; init; }
}
