# Project audit

## Scope and baseline

The local solution contains one .NET Framework 4.7.2 WinForms project. The local working tree already had changes in PMS/AdminPasswordSetup.cs and PMS/PMS.csproj. A local branch, `local/pms-audit-20261204`, was created without discarding those changes. No remote commit or push was made during the audit pass.

Debug and Release built before the refactor. The local database was inspected through read-only metadata and aggregate queries. No database migration was executed during the audit pass. The later catalog offers extension ran its additive migration locally.

The requested authentication and authorization security review and changes were outside the scope of this work. No security assessment or approval is implied. See SECURITY_REVIEW.md for the scope status.

## Prioritized findings

| Priority | Finding | Disposition |
|---|---|---|
| P0 | Upstream license notice was absent from this local tree. | Added the upstream MIT notice and attribution. |
| P0 | Catalog photos came from an external retailer. Permission to redistribute was not established. | Documented sources and the need to obtain permission or replace images. |
| P1 | Storefront and Orders/OrderItems use different product structures. Local Orders and OrderItems were empty while ProductTable held legacy item rows. | Proposed a parallel schema and migration plan. No data was moved. |
| P1 | Stock deduction matches names and skips untracked quantities. All 103 local catalog rows had no quantity set. | Documented the limitation. Added validation to stock saves. ID-based movement accounting remains future work. |
| P1 | Functions.GetData and setData catch errors and return an empty table or zero. Callers can mistake failures for valid results. | Retained the helper pending a caller-by-caller migration. |
| P2 | Stock model and data access were embedded in the admin UI file. | Moved them to Models and Data without changing the order workflow. |
| P2 | Seven business grids repeated styling. The cart event was also bound in both code and the designer. | Centralized grid styling and removed the extra code binding. |
| P2 | System.Data.SqlClient is widely used while the project also references Microsoft.Data.SqlClient. | Retained both dependencies. Provider consolidation needs a separate compatibility pass. |
| P3 | Product-specific forms and designers remain in the project. | Retained them. Textual references alone cannot prove that removal is safe. |

## Inventory and limits

FILE_INVENTORY.csv lists tracked and untracked non-ignored files, project inclusion, designer parent relationships, image dimensions, upstream hash comparisons, and available class, method and reference information. It excludes generated build directories and the inventory file itself. Some files receive metadata only. The generator deliberately excludes account and mixed-purpose files from source parsing. Its regular expressions are not a C# compiler, so references and usage assessments are provisional.

Designer and RESX files remain paired with their forms. No legacy source, resource or database table was removed. A runtime navigation pass is required before proposing any deletion.

## Remaining work

Prioritize a disposable-database migration rehearsal and a single ID-based order service. Then migrate helper callers in small groups, add integration tests and reconcile the legacy product forms. Batch receiving, expiry enforcement, purchase workflows, full order reports and employee-specific workflows remain unfinished.

The inventory reflects the local working tree at generation time. Local-only changes may differ from the published repository.
