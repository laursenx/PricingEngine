using PricingEngine.Models;
using PricingEngine.Services;

var discountCodes = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
{
    ["WELCOME5"] = 5m,
    ["SUMMER10"] = 10m,
};

var pricingService = new PricingService([
    new QuantityDiscountRule(),
    new BusinessCustomerDiscountRule(),
    new CodeDiscountRule(discountCodes),
]);

var testCases = new List<PricingContext>
{
    new()
    {
        ProductName = "Laptop Stand",
        UnitPrice = 100m,
        Quantity = 1,
        CustomerType = CustomerType.Standard,
    },
    new()
    {
        ProductName = "USB-C Dock",
        UnitPrice = 100m,
        Quantity = 3,
        CustomerType = CustomerType.Standard,
    },
    new()
    {
        ProductName = "Mechanical Keyboard",
        UnitPrice = 100m,
        Quantity = 1,
        CustomerType = CustomerType.Business,
    },
    new()
    {
        ProductName = "Wireless Mouse",
        UnitPrice = 100m,
        Quantity = 1,
        CustomerType = CustomerType.Standard,
        DiscountCode = "WELCOME5",
    },
    new()
    {
        ProductName = "USB-C Dock",
        UnitPrice = 100m,
        Quantity = 3,
        CustomerType = CustomerType.Business,
    },
    new()
    {
        ProductName = "USB-C Dock",
        UnitPrice = 899m,
        Quantity = 5,
        CustomerType = CustomerType.Business,
        DiscountCode = "SUMMER10",
    },
};

foreach (var tc in testCases)
{
    var result = pricingService.Calculate(tc);

    Console.WriteLine($"--- {tc.ProductName} (x{tc.Quantity}) ---");
    Console.WriteLine($"Customer: {tc.CustomerType}, Unit price: {tc.UnitPrice:N2}");

    if (!string.IsNullOrEmpty(tc.DiscountCode))
        Console.WriteLine($"Discount code: {tc.DiscountCode}");

    foreach (var d in result.AppliedDiscounts)
        Console.WriteLine($"  {d.RuleName}: -{d.DiscountAmount:N2} ({d.DiscountPercentage}%)");

    if (result.AppliedDiscounts.Count == 0)
        Console.WriteLine("  No discounts");

    Console.WriteLine($"Total: {result.OriginalPrice:N2} -> {result.FinalPrice:N2}\n");
}
