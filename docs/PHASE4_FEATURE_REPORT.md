# Phase 4 feature report

## Inventory reporting

The Stock & analytics window now offers a Stock report preview for the currently displayed inventory table. It includes the product ID, name, quantity and status. The report uses the loaded view and does not update inventory.

The Low stock report includes low and out-of-stock entries. The workspace also offers an Expiry (Medicines) view and print preview for expired entries and entries due within 30 days. This view reads the separate `Medicines` table. It does not infer expiry dates for storefront products. The inspected database returned zero matching rows.

Sales (legacy) displays placed item rows and their unit prices, with search and print preview. The source does not contain order dates or reliable order grouping. The report therefore cannot provide date-based sales totals.

## Print preview

`ReportPrinter` resets its row position when a new print or preview pass begins. Pages reserve space for the footer and final total. Product, name and description columns receive more space than other columns.

## Verification and limits

Physical printer output, preview-to-print behavior and multi-page layout still need an interactive printer test. Storefront batch expiry, stock movement reporting, the legacy order migration and expanded employee workflows remain open. Payment remains a demo.
