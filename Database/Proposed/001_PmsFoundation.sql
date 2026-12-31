-- Proposal only. Review docs/DATABASE_MIGRATION_PLAN.md before running in a test database.
-- Creates an empty parallel schema. Does not modify or migrate existing records.
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL OR COL_LENGTH(N'dbo.Users', N'UserId') IS NULL
    THROW 50000, 'Expected dbo.Users(UserId) was not found.', 1;
IF SCHEMA_ID(N'pms_next') IS NULL EXEC(N'CREATE SCHEMA pms_next');
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'pms_next.Categories', N'U') IS NULL
CREATE TABLE pms_next.Categories (
    CategoryId int IDENTITY PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);
IF OBJECT_ID(N'pms_next.Suppliers', N'U') IS NULL
CREATE TABLE pms_next.Suppliers (
    SupplierId int IDENTITY PRIMARY KEY,
    Name nvarchar(150) NOT NULL,
    ContactDetails nvarchar(300) NULL,
    IsActive bit NOT NULL DEFAULT 1
);
IF OBJECT_ID(N'pms_next.Products', N'U') IS NULL
CREATE TABLE pms_next.Products (
    ProductId int IDENTITY PRIMARY KEY,
    SKU nvarchar(50) NOT NULL UNIQUE,
    Name nvarchar(150) NOT NULL,
    CategoryId int NULL REFERENCES pms_next.Categories(CategoryId),
    UnitPrice decimal(19,4) NOT NULL CHECK (UnitPrice >= 0),
    ReorderLevel int NOT NULL DEFAULT 0 CHECK (ReorderLevel >= 0),
    PrescriptionRequired bit NOT NULL DEFAULT 0,
    IsActive bit NOT NULL DEFAULT 1
);
IF OBJECT_ID(N'pms_next.PurchaseOrders', N'U') IS NULL
CREATE TABLE pms_next.PurchaseOrders (
    PurchaseOrderId int IDENTITY PRIMARY KEY,
    SupplierId int NOT NULL REFERENCES pms_next.Suppliers(SupplierId),
    CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Status nvarchar(20) NOT NULL CHECK (Status IN ('Draft','Ordered','Received','Cancelled'))
);
IF OBJECT_ID(N'pms_next.PurchaseOrderItems', N'U') IS NULL
CREATE TABLE pms_next.PurchaseOrderItems (
    PurchaseOrderItemId int IDENTITY PRIMARY KEY,
    PurchaseOrderId int NOT NULL REFERENCES pms_next.PurchaseOrders(PurchaseOrderId),
    ProductId int NOT NULL REFERENCES pms_next.Products(ProductId),
    Quantity int NOT NULL CHECK (Quantity > 0),
    UnitCost decimal(19,4) NOT NULL CHECK (UnitCost >= 0),
    UNIQUE (PurchaseOrderId, ProductId)
);
IF OBJECT_ID(N'pms_next.ProductBatches', N'U') IS NULL
CREATE TABLE pms_next.ProductBatches (
    BatchId int IDENTITY PRIMARY KEY,
    ProductId int NOT NULL REFERENCES pms_next.Products(ProductId),
    BatchCode nvarchar(60) NOT NULL,
    ExpiryDate date NULL,
    UnitCost decimal(19,4) NOT NULL CHECK (UnitCost >= 0),
    UNIQUE (ProductId, BatchCode),
    UNIQUE (ProductId, BatchId)
);
IF OBJECT_ID(N'pms_next.Carts', N'U') IS NULL
CREATE TABLE pms_next.Carts (
    CartId int IDENTITY PRIMARY KEY,
    UserId int NOT NULL UNIQUE REFERENCES dbo.Users(UserId),
    UpdatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'pms_next.CartItems', N'U') IS NULL
CREATE TABLE pms_next.CartItems (
    CartId int NOT NULL REFERENCES pms_next.Carts(CartId),
    ProductId int NOT NULL REFERENCES pms_next.Products(ProductId),
    Quantity int NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (CartId, ProductId)
);
IF OBJECT_ID(N'pms_next.Orders', N'U') IS NULL
CREATE TABLE pms_next.Orders (
    OrderId int IDENTITY PRIMARY KEY,
    UserId int NOT NULL REFERENCES dbo.Users(UserId),
    OrderReference nvarchar(40) NOT NULL UNIQUE,
    SubmissionId uniqueidentifier NOT NULL UNIQUE,
    CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Status nvarchar(20) NOT NULL CHECK (Status IN ('Pending','Processing','Completed','Cancelled')),
    PaymentStatus nvarchar(20) NOT NULL DEFAULT 'Demo' CHECK (PaymentStatus IN ('Demo','Unpaid')),
    TotalAmount decimal(19,4) NOT NULL CHECK (TotalAmount >= 0)
);
IF OBJECT_ID(N'pms_next.OrderItems', N'U') IS NULL
CREATE TABLE pms_next.OrderItems (
    OrderItemId int IDENTITY PRIMARY KEY,
    OrderId int NOT NULL REFERENCES pms_next.Orders(OrderId),
    ProductId int NOT NULL REFERENCES pms_next.Products(ProductId),
    ProductNameSnapshot nvarchar(150) NOT NULL,
    UnitPriceSnapshot decimal(19,4) NOT NULL CHECK (UnitPriceSnapshot >= 0),
    Quantity int NOT NULL CHECK (Quantity > 0)
);
IF OBJECT_ID(N'pms_next.StockMovements', N'U') IS NULL
CREATE TABLE pms_next.StockMovements (
    MovementId bigint IDENTITY PRIMARY KEY,
    ProductId int NOT NULL,
    BatchId int NOT NULL,
    OrderId int NULL REFERENCES pms_next.Orders(OrderId),
    PurchaseOrderId int NULL REFERENCES pms_next.PurchaseOrders(PurchaseOrderId),
    QuantityDelta int NOT NULL CHECK (QuantityDelta <> 0),
    Reason nvarchar(100) NOT NULL,
    CreatedUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (ProductId, BatchId) REFERENCES pms_next.ProductBatches(ProductId, BatchId)
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'pms_next.StockMovements') AND name=N'IX_StockMovements_Batch')
    CREATE INDEX IX_StockMovements_Batch ON pms_next.StockMovements(BatchId, CreatedUtc);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'pms_next.Orders') AND name=N'IX_Orders_UserDate')
    CREATE INDEX IX_Orders_UserDate ON pms_next.Orders(UserId, CreatedUtc);
COMMIT TRANSACTION;
