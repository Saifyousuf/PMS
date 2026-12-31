# Presentation and viva guide

## Five-minute presentation

1. Introduce the pharmacy workflow and the project objectives.
2. Show the storefront, category filters and offers.
3. Explain the cart, demo checkout and stock checks. Use a prepared test database for any demonstration that writes records.
4. Show the admin stock and reporting views.
5. Explain the model, repository and form responsibilities, then finish with current limitations.

## OOP2 questions

**Where is encapsulation used?** `CatalogProduct.Price` rejects negative values. `OrderItem` sets its values in its constructor.

**Where is polymorphism used?** `CatalogProduct` calls `IPriceCalculator`. `OfferPriceCalculator` supplies the default behavior.

**Why use constructor overloading?** `OrderItem` accepts either one unit or an explicit quantity.

**Where is inheritance used?** `Cart` and `payment` inherit shared behavior from `ModernForm`.

**Why use an enum?** `StockState` represents a limited set of stock conditions without relying on arbitrary strings in the calculation.

## Database and architecture questions

**What does a transaction do?** It groups related changes so the checkout can commit stock and status updates together. An uncommitted transaction is rolled back when disposed.

**Why use a repository?** `CheckoutRepository` owns the database transaction. The form displays the result and handles navigation.

**What is a foreign key?** It relates a child row to a parent key. `OrderItems.OrderId` references `Orders.OrderId` in the inspected database.

**Why use decimal for prices?** Decimal supports base-10 calculations suitable for money. Some legacy SQL columns still use floating-point values.

**What remains incomplete?** Payment is a demo. Storefront orders use legacy rows, stock is matched by name and batch expiry is not connected to checkout. Live integration and printer tests remain outstanding.

## Code walkthrough

Start with `CatalogReader.Load`, then follow `CatalogProduct.SalePrice` to `OfferPriceCalculator`. Next, follow `payment` to `CheckoutRepository.PlaceOrder`, `OrderSummary` and `InventoryData.DecrementForOrder`. The receipt is passed to `ReportPrinter` for preview.
