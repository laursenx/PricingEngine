using PricingEngine.Interfaces;
using PricingEngine.Models;

namespace PricingEngine.Services;

public class PricingService : IPricingService
{
    private readonly IEnumerable<IDiscountRule> _rules;

    public PricingService(IEnumerable<IDiscountRule> rules)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    public PricingResult Calculate(PricingContext context)
    {
        if (context.UnitPrice <= 0)
            throw new ArgumentException("Unit price must be greater than 0.", nameof(context));

        if (context.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than 0.", nameof(context));

        decimal originalPrice = context.UnitPrice * context.Quantity;
        var appliedDiscounts = new List<AppliedDiscount>();

        foreach (var rule in _rules)
        {
            var discount = rule.Evaluate(context);
            if (discount is not null)
            {
                appliedDiscounts.Add(discount);
            }
        }

        decimal totalDiscount = appliedDiscounts.Sum(d => d.DiscountAmount);
        decimal finalPrice = Math.Max(0, originalPrice - totalDiscount);

        return new PricingResult
        {
            OriginalPrice = originalPrice,
            FinalPrice = finalPrice,
            AppliedDiscounts = appliedDiscounts,
        };
    }
}
