IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers (
        Id             nvarchar(20)  NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
        Name           nvarchar(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE,
        ContactPerson  nvarchar(150) NOT NULL CONSTRAINT DF_Suppliers_Contact DEFAULT (N''),
        Phone          nvarchar(50)  NOT NULL CONSTRAINT DF_Suppliers_Phone DEFAULT (N''),
        Email          nvarchar(150) NOT NULL CONSTRAINT DF_Suppliers_Email DEFAULT (N''),
        Address        nvarchar(300) NOT NULL CONSTRAINT DF_Suppliers_Address DEFAULT (N''),
        IsActive       bit           NOT NULL CONSTRAINT DF_Suppliers_Active DEFAULT (1)
    );
END;

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        Name nvarchar(100) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY
    );
END;

IF OBJECT_ID(N'dbo.Medicines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Medicines (
        Id            nvarchar(20)  NOT NULL CONSTRAINT PK_Medicines PRIMARY KEY,
        Name          nvarchar(150) NOT NULL,
        Dosage        nvarchar(50)  NOT NULL CONSTRAINT DF_Medicines_Dosage DEFAULT (N''),
        Category      nvarchar(100) NOT NULL CONSTRAINT FK_Medicines_Categories REFERENCES dbo.Categories (Name) ON UPDATE CASCADE,
        SupplierId    nvarchar(20)  NOT NULL CONSTRAINT FK_Medicines_Suppliers REFERENCES dbo.Suppliers (Id),
        Price         decimal(18,2) NOT NULL CONSTRAINT CK_Medicines_Price CHECK (Price >= 0),
        Quantity      int           NOT NULL CONSTRAINT CK_Medicines_Quantity CHECK (Quantity >= 0),
        ReorderLevel  int           NOT NULL CONSTRAINT DF_Medicines_Reorder DEFAULT (20),
        ExpiryDate    date          NULL,
        CONSTRAINT UQ_Medicines_NameDosage UNIQUE (Name, Dosage)
    );
END;

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username      nvarchar(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        FullName      nvarchar(100) NOT NULL,
        Role          nvarchar(20)  NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Owner', N'Employee')),
        PasswordHash  nvarchar(300) NOT NULL,
        IsActive      bit           NOT NULL CONSTRAINT DF_Users_Active DEFAULT (1),
        CreatedAt     datetime2(0)  NOT NULL CONSTRAINT DF_Users_Created DEFAULT (SYSDATETIME()),
        LastLoginAt   datetime2(0)  NULL
    );
END;

IF OBJECT_ID(N'dbo.AppMeta', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppMeta (
        MetaKey    nvarchar(50)  NOT NULL CONSTRAINT PK_AppMeta PRIMARY KEY,
        MetaValue  nvarchar(200) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.StockMovements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockMovements (
        MovementId      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockMovements PRIMARY KEY,
        MedicineId      nvarchar(20)  NOT NULL CONSTRAINT FK_StockMovements_Medicines REFERENCES dbo.Medicines (Id),
        QuantityChange  int           NOT NULL,
        Reason          nvarchar(20)  NOT NULL CONSTRAINT CK_StockMovements_Reason CHECK (Reason IN (N'Delivery', N'Sale', N'Damaged', N'Expired', N'Returned', N'StockCount')),
        Note            nvarchar(200) NOT NULL CONSTRAINT DF_StockMovements_Note DEFAULT (N''),
        UserId          int           NOT NULL CONSTRAINT FK_StockMovements_Users REFERENCES dbo.Users (UserId),
        CreatedAt       datetime2(0)  NOT NULL CONSTRAINT DF_StockMovements_Created DEFAULT (SYSDATETIME())
    );
END;

IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales (
        SaleId              int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Sales PRIMARY KEY,
        SoldAt              datetime2(0)  NOT NULL CONSTRAINT DF_Sales_SoldAt DEFAULT (SYSDATETIME()),
        UserId              int           NOT NULL CONSTRAINT FK_Sales_Users REFERENCES dbo.Users (UserId),
        Subtotal            decimal(18,2) NOT NULL,
        DiscountType        nvarchar(20)  NOT NULL CONSTRAINT DF_Sales_DiscountType DEFAULT (N'None')
                                          CONSTRAINT CK_Sales_DiscountType CHECK (DiscountType IN (N'None', N'Senior', N'PWD')),
        DiscountHolderName  nvarchar(100) NOT NULL CONSTRAINT DF_Sales_HolderName DEFAULT (N''),
        DiscountIdNo        nvarchar(50)  NOT NULL CONSTRAINT DF_Sales_IdNo DEFAULT (N''),
        DiscountAmount      decimal(18,2) NOT NULL CONSTRAINT DF_Sales_DiscountAmount DEFAULT (0),
        Total               decimal(18,2) NOT NULL,
        AmountPaid          decimal(18,2) NOT NULL,
        CONSTRAINT CK_Sales_DiscountId CHECK (DiscountType = N'None' OR (DiscountIdNo <> N'' AND DiscountHolderName <> N'')),
        CONSTRAINT CK_Sales_Paid CHECK (AmountPaid >= Total)
    );
END;

IF OBJECT_ID(N'dbo.SaleItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleItems (
        SaleItemId  int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleItems PRIMARY KEY,
        SaleId      int           NOT NULL CONSTRAINT FK_SaleItems_Sales REFERENCES dbo.Sales (SaleId),
        MedicineId  nvarchar(20)  NOT NULL CONSTRAINT FK_SaleItems_Medicines REFERENCES dbo.Medicines (Id),
        Quantity    int           NOT NULL CONSTRAINT CK_SaleItems_Quantity CHECK (Quantity > 0),
        UnitPrice   decimal(18,2) NOT NULL
    );
END;