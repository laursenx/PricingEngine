using PricingEngine.Models;
using PricingEngine.Services;

namespace PricingEngine.Tests;

public class PricingEngineTests
{
    private readonly PricingService _sut; // System Under Test

    public PricingEngineTests()
    {
        var discountCodes = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["WELCOME5"] = 5m,
            ["SUMMER10"] = 10m,
        };

        _sut = new PricingService([
            new QuantityDiscountRule(),
            new BusinessCustomerDiscountRule(),
            new CodeDiscountRule(discountCodes),
        ]);
    }

    // No discounts
    [Fact]
    public void Calculate_NoDiscountsApply_ReturnsOriginalPrice()
    {
        var result = _sut.Calculate(ValidContext());

        Assert.Equal(100m, result.FinalPrice);
        Assert.Empty(result.AppliedDiscounts);
    }

    // Quantity discount
    [Fact]
    public void Calculate_QuantityMeetsThreshold_Applies5Percent()
    {
        var result = _sut.Calculate(ValidContext(quantity: 3));

        Assert.Equal(285m, result.FinalPrice);
        Assert.Single(result.AppliedDiscounts);
        Assert.Equal("Quantity discount", result.AppliedDiscounts[0].RuleName);
    }

    [Fact]
    public void Calculate_QuantityBelowThreshold_NoQuantityDiscount()
    {
        var result = _sut.Calculate(ValidContext(quantity: 2));

        Assert.Equal(200m, result.FinalPrice);
        Assert.Empty(result.AppliedDiscounts);
    }

    // Business customer discount
    [Fact]
    public void Calculate_BusinessCustomer_Applies10Percent()
    {
        var result = _sut.Calculate(ValidContext(customerType: CustomerType.Business));

        Assert.Equal(90m, result.FinalPrice);
        Assert.Single(result.AppliedDiscounts);
        Assert.Equal("Business customer discount", result.AppliedDiscounts[0].RuleName);
    }

    // Discount code
    [Fact]
    public void Calculate_ValidDiscountCode_Applies5Percent()
    {
        var result = _sut.Calculate(ValidContext(discountCode: "WELCOME5"));

        Assert.Equal(95m, result.FinalPrice);
        Assert.Single(result.AppliedDiscounts);
    }

    [Fact]
    public void Calculate_InvalidDiscountCode_IsIgnored()
    {
        var result = _sut.Calculate(ValidContext(discountCode: "INVALID"));

        Assert.Equal(100m, result.FinalPrice);
        Assert.Empty(result.AppliedDiscounts);
    }

    // Combined discounts
    [Fact]
    public void Calculate_QuantityAndBusinessCustomer_StacksDiscounts()
    {
        var result = _sut.Calculate(ValidContext(quantity: 3, customerType: CustomerType.Business));

        Assert.Equal(255m, result.FinalPrice);
        Assert.Equal(2, result.AppliedDiscounts.Count);
    }

    // Helpers
    private static PricingContext ValidContext(
        int quantity = 1,
        CustomerType customerType = CustomerType.Standard,
        string? discountCode = null
    ) =>
        new PricingContext
        {
            ProductName = "Test",
            UnitPrice = 100m,
            Quantity = quantity,
            CustomerType = customerType,
            DiscountCode = discountCode,
        };
}
