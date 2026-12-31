# Database schema snapshot

Read-only metadata from the local SQL Server database on 2026-12-04. No table records were exported. Other installations may differ.
Account tables are listed by name only. The snapshot excludes SQL Server's diagram metadata from column details.

## Tables

dbo.ContactsTable, dbo.Departments, dbo.Employees, dbo.Medicines, dbo.mProduct, dbo.OrderItems, dbo.Orders, dbo.ProductTable, dbo.RequestOrderTable, dbo.ReviewsTable, dbo.Salaries, dbo.SignUpTable, dbo.SiteReviews, dbo.StoreProfile, dbo.sysdiagrams, dbo.Users

## Business columns

| Table | Column | SQL type | Nullable | Identity |
|---|---|---|---|---|
| ContactsTable | name | varchar(50) | yes | no |
| ContactsTable | email | varchar(50) | yes | no |
| ContactsTable | message | varchar(max) | yes | no |
| Departments | DepartmentId | int | no | yes |
| Departments | DepartmentName | nvarchar(100) | no | no |
| Employees | EmployeeId | int | no | yes |
| Employees | FullName | nvarchar(120) | no | no |
| Employees | Phone | nvarchar(30) | yes | no |
| Employees | DepartmentId | int | yes | no |
| Employees | DailySalary | decimal(12,2) | no | no |
| Employees | JoiningDate | date | no | no |
| Employees | IsActive | bit | no | no |
| Employees | UserId | int | yes | no |
| Employees | DateOfBirth | date | yes | no |
| Employees | Gender | nvarchar(50) | yes | no |
| Medicines | MedicineId | int | no | yes |
| Medicines | MedicineName | nvarchar(150) | no | no |
| Medicines | Category | nvarchar(80) | no | no |
| Medicines | UnitPrice | decimal(12,2) | no | no |
| Medicines | Quantity | int | no | no |
| Medicines | ReorderLevel | int | no | no |
| Medicines | ExpiryDate | date | yes | no |
| Medicines | CreatedAt | datetime2 | no | no |
| OrderItems | OrderItemId | int | no | yes |
| OrderItems | OrderId | int | no | no |
| OrderItems | MedicineId | int | no | no |
| OrderItems | Quantity | int | no | no |
| OrderItems | UnitPrice | decimal(12,2) | no | no |
| Orders | OrderId | int | no | yes |
| Orders | UserId | int | no | no |
| Orders | OrderDate | datetime2 | no | no |
| Orders | TotalAmount | decimal(12,2) | no | no |
| Orders | Status | nvarchar(30) | no | no |
| ProductTable | pID | varchar(50) | no | no |
| ProductTable | pName | varchar(50) | yes | no |
| ProductTable | price | float | yes | no |
| ProductTable | pStatus | varchar(50) | yes | no |
| ProductTable | username | varchar(50) | yes | no |
| RequestOrderTable | productname | varchar(50) | no | no |
| RequestOrderTable | strength | varchar(50) | no | no |
| RequestOrderTable | quantity | int | no | no |
| RequestOrderTable | receivername | varchar(50) | no | no |
| RequestOrderTable | receiverphone | varchar(50) | no | no |
| RequestOrderTable | region | varchar(50) | no | no |
| RequestOrderTable | city | varchar(50) | no | no |
| RequestOrderTable | area | varchar(50) | no | no |
| RequestOrderTable | address | varchar(50) | no | no |
| RequestOrderTable | receiveremail | varchar(50) | yes | no |
| ReviewsTable | username | varchar(50) | no | no |
| ReviewsTable | reviews | varchar(max) | yes | no |
| Salaries | SalaryId | int | no | yes |
| Salaries | EmployeeId | int | no | no |
| Salaries | Amount | decimal(12,2) | no | no |
| Salaries | PaymentDate | datetime2 | no | no |
| Salaries | Attendance | int | no | no |
| Salaries | Period | nvarchar(50) | yes | no |
| SiteReviews | ReviewId | int | no | yes |
| SiteReviews | DisplayName | nvarchar(80) | no | no |
| SiteReviews | Rating | int | no | no |
| SiteReviews | Comment | nvarchar(1000) | no | no |
| SiteReviews | CreatedAt | datetime2 | no | no |
| SiteReviews | IsApproved | bit | no | no |
| StoreProfile | Id | int | no | no |
| StoreProfile | Address | nvarchar(300) | yes | no |
| StoreProfile | PhonePrimary | varchar(20) | no | no |
| StoreProfile | PhoneSecondary | varchar(20) | no | no |
| StoreProfile | Email | nvarchar(254) | no | no |
| StoreProfile | Photo | varbinary(max) | yes | no |
| mProduct | pID | int | yes | no |
| mProduct | pName | varchar(50) | yes | no |
| mProduct | Price | float | yes | no |
| mProduct | StockQuantity | int | yes | no |
| mProduct | ReorderLevel | int | no | no |
| mProduct | CatalogCategory | nvarchar(50) | yes | no |
| mProduct | ImageKey | varchar(40) | yes | no |

## Business indexes

| Table | Index | Columns in key order | Primary | Unique |
|---|---|---|---|---|
| Departments | PK__Departme__B2079BED84F0A64D | DepartmentId | True | True |
| Departments | UQ__Departme__D949CC34796FE019 | DepartmentName | False | True |
| Employees | PK__Employee__7AD04F11A63D8A19 | EmployeeId | True | True |
| Employees | UX_Employees_UserId | UserId | False | True |
| Medicines | PK__Medicine__4F2128909EB5B712 | MedicineId | True | True |
| OrderItems | PK__OrderIte__57ED06811E025A07 | OrderItemId | True | True |
| Orders | PK__Orders__C3905BCF851826A9 | OrderId | True | True |
| ProductTable | PK_ProductTable | pID | True | True |
| ReviewsTable | PK_ReviewsTable | username | True | True |
| Salaries | PK__Salaries__4BE20457A8E27607 | SalaryId | True | True |
| SiteReviews | PK__SiteRevi__74BC79CE3EF53BE9 | ReviewId | True | True |
| StoreProfile | PK__StorePro__3214EC074F03C1F3 | Id | True | True |

## Business foreign keys

| Table | Column | References |
|---|---|---|
| Employees | DepartmentId | Departments.DepartmentId |
| Employees | UserId | Users.UserId |
| OrderItems | MedicineId | Medicines.MedicineId |
| OrderItems | OrderId | Orders.OrderId |
| Orders | UserId | Users.UserId |
| ReviewsTable | username | SignUpTable.username |
| Salaries | EmployeeId | Employees.EmployeeId |

## Business check constraints

| Table | Constraint | Definition |
|---|---|---|
| Medicines | CK__Medicines__Quant__5441852A | `([Quantity]>=(0))` |
| Medicines | CK__Medicines__UnitP__534D60F1 | `([UnitPrice]>=(0))` |
| mProduct | CK_mProduct_ReorderLevel | `([ReorderLevel]>=(0))` |
| mProduct | CK_mProduct_StockQuantity | `([StockQuantity]>=(0))` |
| OrderItems | CK__OrderItem__Quant__656C112C | `([Quantity]>(0))` |
| Salaries | CK__Salaries__Amount__693CA210 | `([Amount]>(0))` |
| SiteReviews | CK__SiteRevie__Ratin__2BFE89A6 | `([Rating]>=(1) AND [Rating]<=(5))` |
| StoreProfile | CK__StoreProfile__Id__29221CFB | `([Id]=(1))` |

## Observations

- The storefront uses mProduct and ProductTable. The parallel Medicines, Orders and OrderItems tables also exist.
- The observed mProduct price and ProductTable price use float. A decimal representation is proposed for the next schema.
- The local mProduct snapshot had 103 rows with no stock quantity set. The local Orders and OrderItems tables had zero rows.
- ProductTable had two Cart and five Order placed rows at inspection time. These are item rows, so they cannot establish the number of orders.
- The existing OrderItems foreign key refers to Medicines. It does not refer to mProduct.
- This snapshot lists key indexes and check constraints. Default constraints and non-key index columns are not included.

## Catalog presentation extension

The later CatalogOffers migration adds dbo.CatalogPresentation with ProductId (primary key), PackSize, DiscountPercent and OfferActive. It stores presentation metadata separately from the legacy product table, whose ID is not a declared key. The application checks product existence and removes presentation metadata when a product is removed. The local migration produced 103 settings and 30 active demonstration offers.
