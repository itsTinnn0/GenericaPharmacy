IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers (
        Id              nvarchar(20)  NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
        Name            nvarchar(150) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE,
        ContactPerson   nvarchar(150) NOT NULL CONSTRAINT DF_Suppliers_Contact DEFAULT (N''),
        MobileNumber    nvarchar(20)  NOT NULL CONSTRAINT DF_Suppliers_Mobile DEFAULT (N''),
        LandlineNumber  nvarchar(20)  NOT NULL CONSTRAINT DF_Suppliers_Landline DEFAULT (N''),
        Email           nvarchar(150) NOT NULL CONSTRAINT DF_Suppliers_Email DEFAULT (N''),
        Street          nvarchar(200) NOT NULL CONSTRAINT DF_Suppliers_Street DEFAULT (N''),
        City            nvarchar(100) NOT NULL CONSTRAINT DF_Suppliers_City DEFAULT (N''),
        ZipCode         nvarchar(10)  NOT NULL CONSTRAINT DF_Suppliers_Zip DEFAULT (N''),
        IsActive        bit           NOT NULL CONSTRAINT DF_Suppliers_Active DEFAULT (1)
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

IF OBJECT_ID(N'dbo.StockTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockTransactions (
        TransactionId  int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockTransactions PRIMARY KEY,
        MedicineId     nvarchar(20)  NOT NULL CONSTRAINT FK_StockTransactions_Medicines REFERENCES dbo.Medicines (Id) ON DELETE CASCADE,
        DateIn         date          NULL,
        QuantityIn     int           NOT NULL CONSTRAINT DF_StockTransactions_QtyIn DEFAULT (0),
        DateOut        date          NULL,
        QuantityOut    int           NOT NULL CONSTRAINT DF_StockTransactions_QtyOut DEFAULT (0),
        TotalQuantity  int           NOT NULL,
        CONSTRAINT CK_StockTransactions_Quantities CHECK (QuantityIn >= 0 AND QuantityOut >= 0 AND TotalQuantity >= 0),
        CONSTRAINT CK_StockTransactions_InOrOut CHECK (
            (DateIn IS NOT NULL AND QuantityIn > 0 AND DateOut IS NULL AND QuantityOut = 0) OR
            (DateOut IS NOT NULL AND QuantityOut > 0 AND DateIn IS NULL AND QuantityIn = 0))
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