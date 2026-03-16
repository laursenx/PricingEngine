using PricingEngine.Models;

namespace PricingEngine.Interfaces;

public interface IPricingService
{
    PricingResult Calculate(PricingContext context);
}
