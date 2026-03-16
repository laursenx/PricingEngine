using PricingEngine.Interfaces;
using PricingEngine.Models;

namespace PricingEngine.Services;

public class BusinessCustomerDiscountRule : IDiscountRule
{
    private const decimal DiscountPercent = 10m;

    public AppliedDiscount? Evaluate(PricingContext context)
    {
        if (context.CustomerType != CustomerType.Business)
            return null;

        decimal discountAmount = Math.Round(
            context.UnitPrice * context.Quantity * (DiscountPercent / 100m),
            2,
            MidpointRounding.ToEven
        );

        return new AppliedDiscount
        {
            RuleName = "Business customer discount",
            DiscountPercentage = DiscountPercent,
            DiscountAmount = discountAmount,
        };
    }
}
