using PricingEngine.Interfaces;
using PricingEngine.Models;

namespace PricingEngine.Services;

public class QuantityDiscountRule : IDiscountRule
{
    private const int MinQuantity = 3;
    private const decimal DiscountPercent = 5m;

    public AppliedDiscount? Evaluate(PricingContext context)
    {
        if (context.Quantity < MinQuantity)
            return null;

        decimal discountAmount = Math.Round(
            context.UnitPrice * context.Quantity * (DiscountPercent / 100m),
            2,
            MidpointRounding.ToEven
        );

        return new AppliedDiscount
        {
            RuleName = "Quantity discount",
            DiscountPercentage = DiscountPercent,
            DiscountAmount = discountAmount,
        };
    }
}
