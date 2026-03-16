# PricingEngine

Portfolio-opgave (S4.1) – C# konsol-applikation til prisberegning med rabatregler

## What it does

The engine takes a pricing context (product, price, quantity, customer type, discount code) and runs it through a set of discount rules. It returns the final price along with a breakdown of which discounts were applied.

## Project structure

```
PricingEngine/
├── Interfaces/        - Contracts (IDiscountRule, IPricingService)
├── Models/            - Domain objects (context, result, enums)
├── Services/          - Business logic (discount rules + pricing service)
└── Program.cs         - Demo runner with test scenarios

PricingEngine.Tests/
└── PricingEngineTests.cs
```

The pricing service receives discount rules via constructor injection. Each rule implements `IDiscountRule` and has a single responsibility. New rules can be added without modifying existing code (Open/Closed Principle).

## Discount rules

| Rule | Condition | Discount |
|------|-----------|----------|
| Quantity | qty >= 3 | 5% |
| Business customer | customer type is Business | 10% |
| Discount code | valid code provided | depends on code |

Available discount codes:

| Code | Discount |
|------|----------|
| WELCOME5 | 5% |
| SUMMER10 | 10% |

Multiple discounts stack — a business customer ordering 3+ items gets both the quantity and business discount applied.

## Getting started

**Requirements:**
- .NET 10 SDK

### Run it

```bash
dotnet run --project PricingEngine
```

### Example output

```
--- Laptop Stand (x1) ---
Customer: Standard, Unit price: 100,00
  No discounts
Total: 100,00 -> 100,00

--- USB-C Dock (x3) ---
Customer: Standard, Unit price: 100,00
  Quantity discount: -15,00 (5%)
Total: 300,00 -> 285,00

--- Mechanical Keyboard (x1) ---
Customer: Business, Unit price: 100,00
  Business customer discount: -10,00 (10%)
Total: 100,00 -> 90,00
```

## Mock data

### Products

| Product | Price |
|---------|-------|
| Laptop Stand | 299.00 |
| USB-C Dock | 899.00 |
| Mechanical Keyboard | 749.00 |
| Wireless Mouse | 349.00 |

### Customer types

- Standard
- Business

## Tests

```bash
dotnet test
```

Unit tests cover each discount rule in isolation and combined scenarios. No mocking framework needed since the engine is pure business logic with no external dependencies.

### Test scenarios

| ID | Scenario | Input | Expected |
|----|----------|-------|----------|
| TC-01 | No discounts | price=100, qty=1, Standard | 100.00 |
| TC-02 | Quantity discount | price=100, qty=3 | 285.00 |
| TC-03 | Business customer | price=100, qty=1, Business | 90.00 |
| TC-04 | Discount code | price=100, qty=1, WELCOME5 | 95.00 |
| TC-05 | Combined discounts | price=100, qty=3, Business | 255.00 |
| TC-06 | Invalid discount code | price=100, qty=1, INVALID | 100.00 |
| TC-07 | Quantity below threshold | price=100, qty=2 | 200.00 |

## Known limitations

Educational project scoped to business logic only:

- No persistence layer; all data is in-memory
- No HTTP API; runs as a console application
- Discount codes are passed in at startup rather than stored externally

## AI disclosure

AI tools (Claude) assisted with portions of code and documentation.
