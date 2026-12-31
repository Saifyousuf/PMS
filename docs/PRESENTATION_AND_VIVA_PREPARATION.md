# Presentation and viva preparation

## What does SINDROM do?

It is a Windows desktop pharmacy management application. It presents a catalog, customer cart and order flows, staff management and an admin workspace. SQL Server stores application records.

## How does the program start?

The WinForms entry point starts the application and displays its initial form. Forms handle events such as button clicks and navigate to other forms.

## How is data loaded?

The application reads its connection string from configuration. Business data classes open a connection for an operation and dispose it afterward. Older forms also use the shared Functions helper.

## How does stock status work?

StockItem compares the quantity with the reorder level. A missing quantity is shown as Not set, zero is Out of stock, and a positive quantity at or below the reorder level is Low stock.

## How are orders stored today?

The legacy workflow records item rows in ProductTable. The stock helper matches names when decrementing tracked products. A separate proposed schema would link order lines to product IDs and retain price and name snapshots.

## What is a SQL transaction?

A transaction groups related database operations. A service can commit the whole group after success or roll it back when an operation fails. The proposed order service should use this to keep orders and stock movements consistent.

## Why split the code?

A model describes data and rules. A data class handles SQL. A form displays information and reacts to user actions. Separating them makes changes easier to understand and test.

## Likely questions

**Why use decimal for money?** Decimal represents base-10 amounts more predictably than binary floating point. The proposed schema uses decimal columns.

**What is a foreign key?** It connects a value in one table to a key in another table and prevents references to missing rows.

**What is still a demonstration?** Payment is a demo. No real payment gateway is connected. The parallel schema and batch movement workflow are proposals.

**What was reused?** The project adapts S. S. Zobaer Ahmed's MIT-licensed application. The source notice and attribution are included in the repository.

Authentication and password implementation details were not reviewed in this pass. Do not claim that a security assessment was completed.
