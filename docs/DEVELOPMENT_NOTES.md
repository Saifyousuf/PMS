# Development notes

## Completed in this pass

- Created a local branch and documented the original working-tree changes.
- Added upstream license and source attribution.
- Generated a file inventory and read-only database schema snapshot.
- Extracted StockItem and InventoryData from AdminInventory. Stock saves now reject negative inputs before opening a connection.
- Centralized business grid styling for cart, order history, products, employees, departments, payroll and request orders.
- Removed the redundant cart event subscription from code while retaining the designer binding.
- Added six standalone stock status tests.

## Major files

| File | Responsibility and change | Consumers |
|---|---|---|
| PMS/Models/StockItem.cs | Holds quantity and reorder state and calculates its display status. Extracted from the UI file. | InventoryData and admin stock controls |
| PMS/Data/InventoryData.cs | Loads and saves stock using scoped SQL connections. Validates negative inputs. Existing name-based order deduction remains. | Admin inventory and checkout |
| PMS/Controls/BusinessGridStyle.cs | Applies common header, row and selection styling. | Seven business forms |
| PMS/AdminInventory.cs | Keeps the workspace and stock UI while delegating model and data work. | Admin dashboard |
| PMS/Cart.cs | Uses shared styling and relies on its designer event subscription. | Customer cart |
| PMS/PMS.csproj | Includes the new source files. The pre-existing local subtype edit was retained. | MSBuild and Visual Studio |
| Database/Proposed/001_PmsFoundation.sql | Creates an empty parallel schema if explicitly run. It has not been applied. | Future migration work |
| tools/GenerateProjectInventory.py | Produces the file inventory from project metadata, local hashes and an upstream tree snapshot. | Documentation maintenance |

## Deferred

No legacy files were removed. No live database schema was changed. Authentication and authorization work was not performed. The existing generic database helper still needs a staged migration because changing its failure behavior affects many callers.

## Department write handling

Department add, update and delete now check the affected-row count before showing success. The existing helper still catches database exceptions, so the form reports a failed operation when it receives zero. These UI paths were built but were not exercised against live records.
