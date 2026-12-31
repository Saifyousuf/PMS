# User guide

## Start

Open PMS.sln in Visual Studio with the .NET Framework 4.7.2 developer pack. Configure the SQL Server instance in PMS/App.config for your installation. Restore NuGet packages and build PMS. Review the migration plan before applying scripts to an existing database.

## Storefront

Search by product name or select a category. The cart and order workflow uses the existing customer flow. Reviews submitted on the storefront await approval. Contacts save messages for the team.

## Administration

The workspace shows inventory totals and low-stock alerts. Select a business section to search its records. Open management to reach the existing editing form. Stock & analytics lets an administrator enter quantities and reorder levels. Sample preview uses illustrative values without saving them.

Store profile updates branch details and the location image. Reviews opens moderation and Contact inbox displays submitted messages. More settings opens the previous settings workspace.

## Limits

Untracked stock has no quantity until an administrator enters it in Stock & analytics. Checkout stops if a product is missing, ambiguous, or has no stock quantity. The existing order flow still stores legacy item rows and matches stock by product name. The proposed parallel schema is not active. Checkout is a demonstration and does not connect to a payment gateway. Enter verified stock quantities and pack sizes in the administration workspace before using the catalog for orders. Product images without a configured key use a placeholder.
