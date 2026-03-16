using PricingEngine.Models;

namespace PricingEngine.Interfaces;

public interface IDiscountRule
{
    AppliedDiscount? Evaluate(PricingContext context);
}
