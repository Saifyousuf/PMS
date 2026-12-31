# Phase 3 database review

## Scope

The configured SQL Server was inspected using read-only metadata and aggregate queries. No records or schema objects were changed. No migration or backup was executed. This report covers business data structure and transaction behavior.

## Observed relationships

| Child | Parent |
|---|---|
| Employees.DepartmentId | Departments.DepartmentId |
| Employees.UserId | Users.UserId |
| Salaries.EmployeeId | Employees.EmployeeId |
| Orders.UserId | Users.UserId |
| OrderItems.OrderId | Orders.OrderId |
| OrderItems.MedicineId | Medicines.MedicineId |

`mProduct` is the storefront catalog. Its `pID` is nullable and has no primary key in the inspected database. `CatalogPresentation.ProductId` has a primary key but no foreign key to `mProduct` was observed. `ProductTable` stores one row per legacy cart or placed item. Its `pID` is a text key, distinct from the catalog's integer ID.

The separate `Medicines`, `Orders` and `OrderItems` tables have primary keys and the relationships above. The current checkout does not populate those order tables.

## Read-only results

| Check | Count |
|---|---:|
| Catalog rows | 103 |
| Missing catalog IDs | 0 |
| Duplicate catalog ID groups | 0 |
| Untracked stock rows | 103 |
| Orphan presentation rows | 0 |
| Orders rows | 0 |
| OrderItems rows | 0 |
| Legacy placed-item rows | 5 |

Counts describe the inspected database at review time. They do not establish that all installations have the same data.

## Transaction behavior

`CheckoutRepository` reads cart rows, calculates a summary, calls `InventoryData.DecrementForOrder`, updates the cart status and commits within one transaction. Disposal rolls back an uncommitted transaction. Stock is matched by product name and untracked stock stops checkout.

The cart read uses the default isolation level and the status update selects all current cart rows for the customer. Concurrent cart changes can therefore make the rows updated differ from the rows used for stock deduction. A proposed improvement is to hold the selected cart rows for the transaction, update only those rows, and check the affected count. Test concurrent checkout and cart changes in an isolated database before rollout. This behavior change requires approval.

## Proposed migration and recovery plan

1. Obtain approval for the exact database and maintenance window. Take a SQL Server backup using the normal administration process and verify that it restores to an isolated database.
2. Rehearse on the restored copy. Confirm IDs, names, prices, stock and presentation references. Resolve ambiguous mappings with the owner. Preserve legacy history without inventing order groupings.
3. Propose additive keys and relationships only after mapping is validated. Plan an ID-based cart and order workflow with price snapshots. Review scripts and affected rows before requesting approval to execute them.
4. Test checkout, insufficient stock, concurrent updates and rollback on the isolated copy. Compare row counts, totals and stock balances.
5. Request separate approval for any live migration or application switch. Keep existing tables and backups intact.
6. If a switch fails, pause writes and reconcile transactions created since the switch before reverting application routing. Restore a backup only into a separately verified database under an approved recovery plan.

The proposed `Database/Proposed/001_PmsFoundation.sql` remains unapplied by this review. No live changes are authorized by this plan.
