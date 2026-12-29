SET NOCOUNT ON;

IF OBJECT_ID(N'[dbo].[GSTMaster]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[GSTMaster]
    (
        [GSTCode] INT PRIMARY KEY,
        [GSTName] VARCHAR(30) NOT NULL UNIQUE,
        [SGSTValue] DECIMAL(5,2) NOT NULL,
        [CGSTValue] DECIMAL(5,2) NOT NULL,
        [IGSTValue] DECIMAL(5,2) NOT NULL,
        [CessValue] DECIMAL(5,2) NOT NULL DEFAULT(0.00),
        [Active] CHAR(1) NOT NULL DEFAULT('Y'),
        [CreatedBy] INT NOT NULL DEFAULT(0),
        [CreatedDate] DATETIME NOT NULL DEFAULT(GETDATE()),
        [ModifiedDate] DATETIME NULL
    );
END;

MERGE [dbo].[GSTMaster] AS target
USING (VALUES
    (1, 'GST-0%', 0.00, 0.00, 0.00, 0.00, 'Y'),
    (2, 'GST-3%', 1.50, 1.50, 3.00, 0.00, 'Y'),
    (3, 'GST-5%', 2.50, 2.50, 5.00, 0.00, 'Y'),
    (4, 'GST-12%', 6.00, 6.00, 12.00, 0.00, 'N'),
    (5, 'GST-18%', 9.00, 9.00, 18.00, 0.00, 'Y'),
    (6, 'GST-28%', 14.00, 14.00, 28.00, 0.00, 'N'),
    (7, 'GST-40%', 20.00, 20.00, 40.00, 0.00, 'Y')
) AS source ([GSTCode], [GSTName], [SGSTValue], [CGSTValue], [IGSTValue], [CessValue], [Active])
ON target.[GSTCode] = source.[GSTCode]
WHEN MATCHED THEN UPDATE SET
    [GSTName] = source.[GSTName],
    [SGSTValue] = source.[SGSTValue],
    [CGSTValue] = source.[CGSTValue],
    [IGSTValue] = source.[IGSTValue],
    [CessValue] = source.[CessValue],
    [Active] = source.[Active]
WHEN NOT MATCHED THEN INSERT
    ([GSTCode], [GSTName], [SGSTValue], [CGSTValue], [IGSTValue], [CessValue], [Active])
VALUES
    (source.[GSTCode], source.[GSTName], source.[SGSTValue], source.[CGSTValue],
     source.[IGSTValue], source.[CessValue], source.[Active]);

IF OBJECT_ID(N'[dbo].[HSNMaster]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[HSNMaster]
    (
        [HSNID] INT IDENTITY(1,1) PRIMARY KEY,
        [HSNCode] VARCHAR(8) NOT NULL UNIQUE,
        [Description] VARCHAR(255) NULL,
        [DefaultGSTCode] INT NULL,
        [Active] CHAR(1) NOT NULL DEFAULT('Y'),
        [CreatedBy] INT NOT NULL DEFAULT(0),
        [CreatedDate] DATETIME NOT NULL DEFAULT(GETDATE()),
        [ModifiedDate] DATETIME NULL,
        CONSTRAINT [FK_HSNMaster_GSTMaster]
            FOREIGN KEY ([DefaultGSTCode]) REFERENCES [dbo].[GSTMaster] ([GSTCode])
    );
END;

IF COL_LENGTH(N'[dbo].[Product]', N'HSNCode') IS NULL
    ALTER TABLE [dbo].[Product] ADD [HSNCode] VARCHAR(8) NULL;

IF COL_LENGTH(N'[dbo].[Product]', N'GSTCode') IS NULL
    ALTER TABLE [dbo].[Product] ADD [GSTCode] INT NOT NULL
        CONSTRAINT [DF_Product_GSTCode] DEFAULT(1);

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE [name] = 'FK_Product_GSTMaster'
)
    ALTER TABLE [dbo].[Product]
        ADD CONSTRAINT [FK_Product_GSTMaster]
        FOREIGN KEY ([GSTCode]) REFERENCES [dbo].[GSTMaster] ([GSTCode]);

IF COL_LENGTH(N'[dbo].[Product]', N'MinStock') IS NOT NULL
    ALTER TABLE [dbo].[Product] DROP CONSTRAINT [DF_Product_MinStock];

IF COL_LENGTH(N'[dbo].[Product]', N'MaxStock') IS NOT NULL
    ALTER TABLE [dbo].[Product] DROP CONSTRAINT [DF_Product_MaxStock];

IF COL_LENGTH(N'[dbo].[Product]', N'MinStock') IS NOT NULL
    ALTER TABLE [dbo].[Product] DROP COLUMN [MinStock];

IF COL_LENGTH(N'[dbo].[Product]', N'MaxStock') IS NOT NULL
    ALTER TABLE [dbo].[Product] DROP COLUMN [MaxStock];

IF OBJECT_ID(N'[dbo].[BrandMaster]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BrandMaster]
    (
        [BrandID] INT NOT NULL PRIMARY KEY,
        [BrandName] VARCHAR(100) NOT NULL UNIQUE,
        [Active] CHAR(1) NOT NULL DEFAULT('Y'),
        [CreatedBy] INT NOT NULL DEFAULT(0),
        [CreatedDate] DATETIME NOT NULL DEFAULT(GETDATE()),
        [ModifiedDate] DATETIME NULL
    );
END;

IF COL_LENGTH(N'[dbo].[Product]', N'BrandID') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BrandID] INT NULL;

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE [name] = 'FK_Product_BrandMaster'
)
    ALTER TABLE [dbo].[Product]
        ADD CONSTRAINT [FK_Product_BrandMaster]
        FOREIGN KEY ([BrandID]) REFERENCES [dbo].[BrandMaster] ([BrandID]);

GO

ALTER PROC [dbo].[SpSaveProduct]
(
    @Name VARCHAR(50),
    @TamilName NVARCHAR(50),
    @AlternativeName VARCHAR(50),
    @CatCode INT,
    @QtyTypeCode INT,
    @CalcBasedRateMast VARCHAR(1),
    @Active VARCHAR(50),
    @CreatedBy INT,
    @LastUpdatedBy INT,
    @BarCode VARCHAR(50),
    @AllowRateChange VARCHAR(1),
    @BarCode2 VARCHAR(50),
    @BarCode3 VARCHAR(50),
    @BarCode4 VARCHAR(50),
    @BarCode5 VARCHAR(50),
    @BarCode1Date DATE,
    @BarCode2Date DATE,
    @BarCode3Date DATE,
    @BarCode4Date DATE,
    @BarCode5Date DATE,
    @MaintainStock CHAR(1),
    @HSNCode VARCHAR(8),
    @GSTCode INT,
    @BrandID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @HSNCode IS NOT NULL AND LTRIM(RTRIM(@HSNCode)) <> ''
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM [dbo].[HSNMaster] WHERE [HSNCode] = @HSNCode)
            INSERT [dbo].[HSNMaster] ([HSNCode], [DefaultGSTCode], [CreatedBy])
            VALUES (@HSNCode, @GSTCode, @CreatedBy);
        ELSE
            UPDATE [dbo].[HSNMaster]
            SET [DefaultGSTCode] = @GSTCode,
                [ModifiedDate] = GETDATE()
            WHERE [HSNCode] = @HSNCode;
    END;

    DECLARE @Code INT =
        (SELECT ISNULL(MAX([Code]), 0) + 1 FROM [dbo].[Product]);

    INSERT [dbo].[Product]
    (
        [Code], [Name], [TamilName], [AlternativeName], [CatCode], [QtyTypeCode],
        [CalcBasedRateMast], [Active], [CreatedBy], [CreatedDateTime],
        [LastUpdatedBy], [LastUpdatedDateTime], [BarCode], [AllowRateChange],
        [BarCode2], [BarCode3], [BarCode4], [BarCode5],
        [BarCode1Date], [BarCode2Date], [BarCode3Date], [BarCode4Date], [BarCode5Date],
        [MaintainStock], [HSNCode], [GSTCode], [BrandID]
    )
    VALUES
    (
        @Code, @Name, @TamilName, @AlternativeName, @CatCode, @QtyTypeCode,
        @CalcBasedRateMast, @Active, @CreatedBy, GETDATE(),
        @LastUpdatedBy, GETDATE(), @BarCode, @AllowRateChange,
        @BarCode2, @BarCode3, @BarCode4, @BarCode5,
        @BarCode1Date, @BarCode2Date, @BarCode3Date, @BarCode4Date, @BarCode5Date,
        @MaintainStock, @HSNCode, @GSTCode, @BrandID
    );
END;
GO

ALTER PROC [dbo].[SpUpdateProduct]
(
    @Code INT,
    @Name VARCHAR(50),
    @TamilName NVARCHAR(50),
    @AlternativeName VARCHAR(50),
    @CatCode INT,
    @QtyTypeCode INT,
    @CalcBasedRateMast VARCHAR(1),
    @Active VARCHAR(50),
    @LastUpdatedBy INT,
    @BarCode VARCHAR(50),
    @AllowRateChange VARCHAR(1),
    @BarCode2 VARCHAR(50),
    @BarCode3 VARCHAR(50),
    @BarCode4 VARCHAR(50),
    @BarCode5 VARCHAR(50),
    @BarCode1Date DATE,
    @BarCode2Date DATE,
    @BarCode3Date DATE,
    @BarCode4Date DATE,
    @BarCode5Date DATE,
    @MaintainStock CHAR(1),
    @HSNCode VARCHAR(8),
    @GSTCode INT,
    @BrandID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @HSNCode IS NOT NULL AND LTRIM(RTRIM(@HSNCode)) <> ''
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM [dbo].[HSNMaster] WHERE [HSNCode] = @HSNCode)
            INSERT [dbo].[HSNMaster] ([HSNCode], [DefaultGSTCode], [CreatedBy])
            VALUES (@HSNCode, @GSTCode, @LastUpdatedBy);
        ELSE
            UPDATE [dbo].[HSNMaster]
            SET [DefaultGSTCode] = @GSTCode,
                [ModifiedDate] = GETDATE()
            WHERE [HSNCode] = @HSNCode;
    END;

    UPDATE [dbo].[Product]
    SET [Name] = @Name,
        [TamilName] = @TamilName,
        [AlternativeName] = @AlternativeName,
        [CatCode] = @CatCode,
        [QtyTypeCode] = @QtyTypeCode,
        [CalcBasedRateMast] = @CalcBasedRateMast,
        [Active] = @Active,
        [LastUpdatedBy] = @LastUpdatedBy,
        [LastUpdatedDateTime] = GETDATE(),
        [BarCode] = @BarCode,
        [AllowRateChange] = @AllowRateChange,
        [BarCode2] = @BarCode2,
        [BarCode3] = @BarCode3,
        [BarCode4] = @BarCode4,
        [BarCode5] = @BarCode5,
        [BarCode1Date] = @BarCode1Date,
        [BarCode2Date] = @BarCode2Date,
        [BarCode3Date] = @BarCode3Date,
        [BarCode4Date] = @BarCode4Date,
        [BarCode5Date] = @BarCode5Date,
        [MaintainStock] = @MaintainStock,
        [HSNCode] = @HSNCode,
        [GSTCode] = @GSTCode,
        [BrandID] = @BrandID
    WHERE [Code] = @Code;
END;
GO

ALTER PROC [dbo].[SpGetProduct]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT P.[SNo], P.[Code], P.[Name], P.[TamilName], P.[AlternativeName],
           P.[CatCode], C.[Name] AS CatName,
           P.[QtyTypeCode], Q.[Name] AS QtyTypeName,
           P.[CalcBasedRateMast] AS CalcBORMCode,
           (CASE WHEN P.[CalcBasedRateMast] = 'Y' THEN 'Yes' ELSE 'No' END) AS CalcBORM,
           P.[AllowRateChange] AS AllowRateChangeCode,
           (CASE WHEN P.[AllowRateChange] = 'Y' THEN 'Yes' ELSE 'No' END) AS AllowRateChange,
           P.[Active] AS ActiveStatusCode,
           (CASE WHEN P.[Active] = 'Y' THEN 'Yes' ELSE 'No' END) AS ActiveStatus,
           P.[CreatedBy], P.[CreatedDateTime], P.[LastUpdatedBy], P.[LastUpdatedDateTime],
           CAST(P.[Code] AS VARCHAR) AS PCodeString,
           P.[BarCode], P.[BarCode2], P.[BarCode3], P.[BarCode4], P.[BarCode5],
           P.[BarCode1Date], P.[BarCode2Date], P.[BarCode3Date], P.[BarCode4Date], P.[BarCode5Date],
           P.[MaintainStock] AS MaintainStockCode,
           (CASE WHEN P.[MaintainStock] = 'Y' THEN 'Yes' ELSE 'No' END) AS MaintainStock,
           P.[HSNCode], P.[GSTCode], G.[GSTName], P.[BrandID], B.[BrandName]
    FROM [dbo].[Product] AS P
    LEFT JOIN [dbo].[Category] AS C ON P.[CatCode] = C.[Code]
    LEFT JOIN [dbo].[Quantity] AS Q ON P.[QtyTypeCode] = Q.[Code]
    LEFT JOIN [dbo].[GSTMaster] AS G ON P.[GSTCode] = G.[GSTCode]
    LEFT JOIN [dbo].[BrandMaster] AS B ON P.[BrandID] = B.[BrandID]
    ORDER BY P.[SNo] ASC;
END;
GO
