# SINDROM Pharmacy Management System

A Windows desktop pharmacy management project for an OOP2 course and portfolio. The application includes a catalog, cart, demo checkout, inventory workspace, staff management and report previews.

## Technology

- C# and Windows Forms on .NET Framework 4.7.2
- SQL Server and ADO.NET
- Visual Studio and MSBuild

## Getting started

1. Open `PMS.sln` in Visual Studio with the .NET Framework 4.7.2 developer pack installed.
2. Restore the project’s NuGet dependencies.
3. Configure `PMSConnectionString` in `PMS/App.config` for your own SQL Server database.
4. Review `docs/DATABASE_SCHEMA.md` and `docs/DATABASE_MIGRATION_PLAN.md` before setting up a database. The repository contains historical scripts and a proposed schema. A clean installation from these scripts has not been rehearsed. Do not run them against a live database without a verified backup and approval.
5. Build and start the project in Visual Studio.

The admin workspace can enter verified stock quantities. Untracked products cannot be checked out. Checkout is a demonstration and does not process payments.

## Tests

From PowerShell in the repository root, run `./tests/RunModelTests.ps1`. These standalone checks do not connect to SQL Server. Build both Debug and Release with MSBuild when verifying changes.

## Architecture

Forms handle interaction. `PMS/Models` contains pricing, stock and order calculations. `PMS/Data` contains catalog, cart, inventory and checkout data operations. Some legacy forms still combine UI and database code. See [architecture](docs/ARCHITECTURE.md) and [OOP2 mapping](docs/OOP2_MAPPING.md).

## Documentation

- [Academic report and diagrams](docs/ACADEMIC_REPORT.md)
- [Presentation and viva](docs/VIVA_GUIDE.md)
- [Database review](docs/DATABASE_PHASE3_REVIEW.md)
- [Feature report](docs/PHASE4_FEATURE_REPORT.md)
- [User guide](docs/USER_GUIDE.md)
- [Verification record](docs/FINAL_VERIFICATION.md)

## Screenshots

![Storefront](docs/screenshots/storefront.jpg)

![Special offers](docs/screenshots/offers.jpg)

## Limitations

The catalog and legacy order rows use different identifiers. Checkout still matches stock by product name. The separate `Orders` and `OrderItems` tables are not used by checkout. Batch expiry and stock movement history are not connected to the storefront. The expiry report reads the separate `Medicines` table. Live checkout, printer output and a complete database migration have not been verified.

## Attribution

This project adapts [S. S. Zobaer Ahmed’s Pharmacy Application Management System](https://github.com/sszobaer/PharmacyApplicationManagementSystem). See [project origin](docs/PROJECT_ORIGIN_AND_ATTRIBUTION.md). Product imagery and listing data are attributed in `Database/ProductImageSources.csv` and `Database/CatalogImageCredits.csv`. Redistribution rights for third-party product images require separate confirmation. The root license file referenced by the older attribution document is currently absent.
