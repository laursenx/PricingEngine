namespace PricingEngine.Models;

public class AppliedDiscount
{
    public required string RuleName { get; init; } = string.Empty;
    public decimal DiscountPercentage { get; init; }
    public decimal DiscountAmount { get; init; }
}
