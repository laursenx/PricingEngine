using PricingEngine.Interfaces;
using PricingEngine.Models;

namespace PricingEngine.Services;

public class CodeDiscountRule : IDiscountRule
{
    private readonly IReadOnlyDictionary<string, decimal> _validCodes;

    public CodeDiscountRule(IReadOnlyDictionary<string, decimal> validCodes)
    {
        _validCodes = validCodes ?? throw new ArgumentNullException(nameof(validCodes));
    }

    public AppliedDiscount? Evaluate(PricingContext context)
    {
        if (string.IsNullOrWhiteSpace(context.DiscountCode))
            return null;

        if (!_validCodes.TryGetValue(context.DiscountCode, out decimal percent))
            return null;

        decimal discountAmount = Math.Round(
            context.UnitPrice * context.Quantity * (percent / 100m),
            2,
            MidpointRounding.ToEven
        );

        return new AppliedDiscount
        {
            RuleName = $"Discount code ({context.DiscountCode})",
            DiscountPercentage = percent,
            DiscountAmount = discountAmount,
        };
    }
}
