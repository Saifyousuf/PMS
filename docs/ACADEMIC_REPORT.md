# SINDROM academic report

## Introduction and problem

Pharmacy teams need a way to browse products, monitor stock and maintain staff records. SINDROM combines these tasks in a Windows desktop application backed by SQL Server.

## Objectives and scope

The project demonstrates WinForms navigation, catalog search, stock status, cart calculations, demo orders, employee and department management, payroll records and report previews. It supports an academic demonstration. Real payment processing and a complete batch-based inventory system are outside the current implementation.

## Requirements

Functional requirements include displaying products by category, managing stock quantities and reorder levels, showing low-stock and expiry views, maintaining staff records and previewing reports. The expiry view uses the separate `Medicines` table.

Non-functional goals include readable desktop controls, predictable decimal calculations, maintainable code and consistent data handling. Builds and model checks provide partial evidence. Full usability and printer verification remain outstanding.

## Architecture

Forms display data and respond to user actions. Models hold business calculations. Data classes access SQL Server. The cart and checkout paths use repositories, while several older forms still use the shared `Functions` helper. See `ARCHITECTURE.md`.

## Use cases

```mermaid
flowchart LR
    Customer[Customer] --> Browse((Browse catalog))
    Customer --> Cart((Manage cart))
    Customer --> Checkout((Place demo order))
    Admin[Administrator] --> Inventory((Manage stock))
    Admin --> Staff((Manage employees and departments))
    Admin --> Reports((Preview reports))
```

## Class relationships

```mermaid
classDiagram
    IPriceCalculator <|.. OfferPriceCalculator
    CatalogProduct --> IPriceCalculator
    OrderSummary o-- OrderItem
    ICheckoutRepository <|.. CheckoutRepository
    CheckoutRepository --> CheckoutReceipt
    CheckoutRepository ..> InventoryData
    ModernForm <|-- Cart
    ModernForm <|-- payment
```

## Checkout sequence

```mermaid
sequenceDiagram
    participant UI as Demo checkout form
    participant Repo as CheckoutRepository
    participant Stock as InventoryData
    participant DB as SQL Server
    UI->>Repo: PlaceOrder
    Repo->>DB: Begin transaction and read cart
    Repo->>Repo: Build order summary
    Repo->>Stock: DecrementForOrder
    Stock->>DB: Check and decrement stock
    Repo->>DB: Update cart status and commit
    Repo-->>UI: CheckoutReceipt
```

This is the successful path. Missing stock or a failed operation prevents completion. Concurrent cart changes still need isolated testing and a reviewed transaction improvement.

## Activity flow

```mermaid
flowchart TD
    A[Start demo checkout] --> B[Load cart]
    B --> C{Cart has items?}
    C -- No --> D[Return without order]
    C -- Yes --> E[Build summary and check stock]
    E --> F{Stock available?}
    F -- No --> G[Stop and roll back]
    F -- Yes --> H[Update status and commit]
    H --> I[Display demo receipt]
```

## Database design

```mermaid
erDiagram
    Departments |o--o{ Employees : department
    Users |o--o| Employees : account
    Employees ||--o{ Salaries : receives
    Users ||--o{ Orders : places
    Orders ||--o{ OrderItems : contains
    Medicines ||--o{ OrderItems : identifies
```

These are observed foreign-key relationships. The storefront uses `mProduct` and legacy `ProductTable` rows. Its checkout does not populate `Orders` or `OrderItems`. `CatalogPresentation` is logically associated with `mProduct` by ID, without an observed foreign key. See `DATABASE_PHASE3_REVIEW.md` for setup and migration limitations.

## OOP2 and testing

`OOP2_MAPPING.md` maps classes, encapsulation, inheritance, interfaces, polymorphism, constructors, enums and collections to real code. `tests/RunModelTests.ps1` runs standalone model checks. Debug and Release builds are separate checks. Database integration and physical printing require an isolated environment and manual verification.

## Limitations and future work

An ID-based order migration, stock movement history, batch expiry tracking, full integration tests and verified payment integration remain future work. Stock values must come from actual inventory. Third-party image reuse requires separate permission.

## Conclusion

The project demonstrates practical desktop application development and incremental separation of UI, models and data access. Its remaining limitations should be resolved before operational use.
