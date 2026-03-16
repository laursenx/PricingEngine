namespace PricingEngine.Models;

public class PricingResult
{
    public decimal OriginalPrice { get; init; }
    public decimal FinalPrice { get; init; }
    public IReadOnlyList<AppliedDiscount> AppliedDiscounts { get; init; } = [];
}
