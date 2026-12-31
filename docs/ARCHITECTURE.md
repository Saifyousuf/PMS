# Architecture

## Current application

Program starts the WinForms application. The project retains designer-generated forms and resources alongside programmatically composed storefront and admin controls. Forms currently contain a mix of presentation and database calls.

Database.ConnectionString reads the application configuration. Functions provides legacy query helpers. InventoryData owns stock queries and updates using System.Data.SqlClient. StockItem describes stock state. BusinessGridStyle applies a shared grid appearance. AdminInventory contains the stock and workspace controls. StorefrontView presents the catalog. InformationPages contains store profile, contact and review views.

## Incremental direction

- Keep forms responsible for input, display and navigation.
- Put database commands in small data classes such as InventoryData.
- Put business rules in testable models or services when they are shared.
- Use one transaction for an order and its stock movements. The proposed schema is not connected to the application.
- Migrate one workflow at a time. Keep designer and resource dependencies intact.

The existing project uses System.Data.SqlClient in most business code and references Microsoft.Data.SqlClient 8.0.0. The local package configuration was preserved. A provider migration needs an independent build and compatibility test.

## Cart and checkout separation

`StorefrontView` and `Cart` call `CartRepository` for cart reads and writes. The repository retains the legacy row format and price refresh behavior. `payment` calls `ICheckoutRepository`, with `CheckoutRepository` as its default implementation. The checkout repository owns the SQL transaction and calls `InventoryData` for stock deduction. It returns a `CheckoutReceipt` for display and print preview. The form retains navigation, messages and demo payment presentation.

The checkout form accepts an `ICheckoutRepository` through an internal constructor so a test can supply another implementation. Other legacy forms still use `Functions` or direct SQL. No database migration is required for this separation.
