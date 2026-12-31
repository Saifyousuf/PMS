# OOP2 mapping

| Concept | Where | Purpose and viva example |
|---|---|---|
| Class and object | `Models/OrderItem.cs` | An order line holds a product name, unit price and quantity. `new OrderItem("A", 10m, 2)` has a line total of 20. |
| Encapsulation | `Models/CatalogProduct.cs`, `Models/OrderItem.cs` | Price rejects negative values. Order line properties are set through the constructor. |
| Inheritance | `ModernForm.cs`, `InformationPages.cs` | Forms share the `ModernForm` behavior. Information pages share the abstract `InformationPage` base. |
| Abstraction | `Models/IPriceCalculator.cs` | A product needs a price calculation without knowing the implementation. |
| Interface and polymorphism | `OfferPriceCalculator`, `CatalogProduct` | The default calculator applies offers. A test can supply a different `IPriceCalculator` implementation. |
| Overloading | `OrderItem` constructors | The two-argument constructor creates one unit. The three-argument version accepts a quantity. |
| Overriding | `ModernForm.OnLoad`, `HealthBanner.OnPaint` | The forms and banner customize framework behavior. |
| Enum | `StockState` in `Models/StockItem.cs` | Stock can be not set, out, low, in stock or invalid. The UI displays a readable label. |
| Collections | `OrderSummary`, `CatalogReader` | A read-only order item collection supplies the total. The catalog reader loads a list of products. |
| LINQ | `StorefrontView.Render` | Filters and groups catalog products for display. |
| Exceptions | `OrderItem`, `CatalogProduct`, `StockItem` | Invalid prices or quantities are rejected before the order proceeds. |

Checkout currently builds an in-memory summary from legacy cart rows. The summary does not introduce a new database order schema or process a payment. Employee and customer forms retain their existing data flows. A shared `Person` hierarchy and payment model are deferred until a real shared domain responsibility is established.
