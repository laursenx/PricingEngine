# Opgave 3 - Pricing Engine

## Formål

Formålet med denne opgave er at demonstrere evnen til at designe ren, testbar og udvidelig kode i C#/.NET ved hjælp af SOLID-principperne. Fokus er på design og forretningslogik frem for database eller HTTP.

## Kort beskrivelse

Der skal implementeres en Pricing Engine, som beregner den endelige pris på et køb baseret på forskellige rabatregler. Systemet modtager information om produkt, pris, antal, kundetype, rabatkode og dato.

## Krav

Systemet skal kunne:

- Modtage en prisberegningskontekst (produkt, pris, antal, kundetype, rabatkode, dato)
- Anvende flere rabatregler
- Returnere en endelig pris
- Returnere hvilke rabatter der blev anvendt
- Understøtte at nye rabatregler kan tilføjes uden at ændre eksisterende kode (Open/Closed Principle)

## Arkitekturkrav

- Rabatregler implementeres som separate klasser
- Alle rabatregler implementerer et fælles interface (f.eks. `IDiscountRule`)
- PricingEngine modtager regler via dependency injection eller en liste af regler
- Hver regel må kun have et ansvar (Single Responsibility Principle)

## Mock-data

### Produkter

| Produkt | Pris |
|---------|------|
| Laptop Stand | 299,00 |
| USB-C Dock | 899,00 |
| Mechanical Keyboard | 749,00 |
| Wireless Mouse | 349,00 |

### Kundetyper

- Standard
- Business

### Rabatkoder

| Kode | Rabat |
|------|-------|
| WELCOME5 | 5% rabat |
| SUMMER10 | 10% rabat |

## Eksempler på rabatregler

- Mængderabat: hvis quantity >= 3, 5% rabat
- Business-kunder, 10% rabat
- Rabatkode anvendes hvis koden er gyldig
- Kampagner kan tilføjes som nye regler

## Testcases

| Testcase | Scenario | Input | Forventet resultat |
|----------|----------|-------|--------------------|
| TC-01 | Ingen rabatter | Pris=100, qty=1, standard kunde | Resultat: 100 |
| TC-02 | Mængderabat | Pris=100, qty=3 | Resultat: 95 |
| TC-03 | Business kunde | Pris=100, qty=1, business | Resultat: 90 |
| TC-04 | Rabatkode | Pris=100, qty=1, code=WELCOME5 | Resultat: 95 |
| TC-05 | Kombinerede rabatter | Pris=100, qty=3, business | Kombineret rabat |
