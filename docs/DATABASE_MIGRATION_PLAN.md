# Database migration plan

## Current state

The local database contains both the storefront tables and a separate Medicines / Orders / OrderItems structure. The application still uses ProductTable for cart and placed item rows. Stock deduction currently matches product names and skips untracked quantities. See DATABASE_SCHEMA.md for observed structures.

## Proposed parallel schema

`Database/Proposed/001_PmsFoundation.sql` creates an empty `pms_next` schema with products, categories, suppliers, purchase orders, batches, stock movements, carts and order snapshots. It requires the existing dbo.Users(UserId) key. It does not migrate records or connect the application to the new tables. The script uses create-if-missing checks and is intended for a fresh parallel schema. Existing incompatible objects require manual review.

## Rollout

1. Back up the database through the normal SQL Server backup process and verify restoration into an isolated test database.
2. Review the proposed schema and execute it only in that test database. Re-run it there to check idempotency.
3. Inventory duplicate product names and IDs across mProduct and Medicines. Prepare an explicit mapping with stable SKUs and decimal prices. Resolve ambiguous mappings manually.
4. Reconcile existing cart and placed-item rows. Legacy rows do not provide reliable order grouping or historical name/price snapshots. Keep them accessible as legacy history; do not invent missing order references.
5. Implement and test a single order service using product IDs, quantity validation, submission IDs and one transaction. Lock the selected batches consistently, check expiry and append stock movements in that transaction.
6. Add inventory receiving and adjustment services, verify balances against movement sums, then pilot the new UI in the test database.
7. Compare counts and totals with the approved mapping. Switch application reads and writes only after acceptance. Keep old tables and backups intact.

## Rollback

Before switching, leave the application on the legacy tables. After a switch, stop writes and reconcile any new transactions before reverting the application. Do not drop either schema. Restore only into a separately verified database under an approved recovery plan. The proposal has not been executed.
