SET NOCOUNT ON;

IF COL_LENGTH(N'[dbo].[Product]', N'BarCode5') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BarCode5] VARCHAR(50) NULL;

IF COL_LENGTH(N'[dbo].[Product]', N'BarCode1Date') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BarCode1Date] DATE NULL;

IF COL_LENGTH(N'[dbo].[Product]', N'BarCode2Date') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BarCode2Date] DATE NULL;

IF COL_LENGTH(N'[dbo].[Product]', N'BarCode3Date') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BarCode3Date] DATE NULL;

IF COL_LENGTH(N'[dbo].[Product]', N'BarCode4Date') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BarCode4Date] DATE NULL;

IF COL_LENGTH(N'[dbo].[Product]', N'BarCode5Date') IS NULL
    ALTER TABLE [dbo].[Product] ADD [BarCode5Date] DATE NULL;

EXEC(N'UPDATE [dbo].[Product]
       SET [BarCode1Date] = ISNULL([BarCode1Date], CAST([CreatedDateTime] AS DATE))
       WHERE [BarCode] IS NOT NULL AND [BarCode1Date] IS NULL;');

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
    @MinStock INT,
    @MaxStock INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Code INT =
        (SELECT ISNULL(MAX([Code]), 0) + 1 FROM [dbo].[Product]);

    INSERT [dbo].[Product]
    (
        [Code], [Name], [TamilName], [AlternativeName], [CatCode], [QtyTypeCode],
        [CalcBasedRateMast], [Active], [CreatedBy], [CreatedDateTime],
        [LastUpdatedBy], [LastUpdatedDateTime], [BarCode], [AllowRateChange],
        [BarCode2], [BarCode3], [BarCode4], [BarCode5],
        [BarCode1Date], [BarCode2Date], [BarCode3Date], [BarCode4Date], [BarCode5Date],
        [MaintainStock], [MinStock], [MaxStock]
    )
    VALUES
    (
        @Code, @Name, @TamilName, @AlternativeName, @CatCode, @QtyTypeCode,
        @CalcBasedRateMast, @Active, @CreatedBy, GETDATE(),
        @LastUpdatedBy, GETDATE(), @BarCode, @AllowRateChange,
        @BarCode2, @BarCode3, @BarCode4, @BarCode5,
        @BarCode1Date, @BarCode2Date, @BarCode3Date, @BarCode4Date, @BarCode5Date,
        @MaintainStock, @MinStock, @MaxStock
    );
END;
GO

-- Diagnostic: verify both product names and all five barcode slots.
-- SELECT [Code], [Name], [BarCode], [BarCode2], [BarCode3], [BarCode4], [BarCode5]
-- FROM [dbo].[Product]
-- WHERE [Name] IN (N'Test 123', N'Test 222')
--    OR [BarCode] IN (N'Test 123', N'Test 222')
--    OR [BarCode2] IN (N'Test 123', N'Test 222')
--    OR [BarCode3] IN (N'Test 123', N'Test 222')
--    OR [BarCode4] IN (N'Test 123', N'Test 222')
--    OR [BarCode5] IN (N'Test 123', N'Test 222');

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
    @MinStock INT,
    @MaxStock INT
)
AS
BEGIN
    SET NOCOUNT ON;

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
        [MinStock] = @MinStock,
        [MaxStock] = @MaxStock
    WHERE [Code] = @Code;
END;
GO

ALTER PROC [dbo].[SpGetProduct]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.[SNo], P.[Code], P.[Name], P.[TamilName], P.[AlternativeName],
        P.[CatCode], C.[Name] AS CatName, P.[QtyTypeCode], Q.[Name] AS QtyTypeName,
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
        P.[MinStock], P.[MaxStock]
    FROM [dbo].[Product] AS P
    LEFT JOIN [dbo].[Category] AS C ON P.[CatCode] = C.[Code]
    LEFT JOIN [dbo].[Quantity] AS Q ON P.[QtyTypeCode] = Q.[Code]
    LEFT JOIN [dbo].[User] AS CU ON P.[CreatedBy] = CU.[Code]
    LEFT JOIN [dbo].[User] AS UU ON P.[LastUpdatedBy] = UU.[Code]
    ORDER BY P.[SNo] ASC;
END;
GO

ALTER PROC [dbo].[SpGetProductRate]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(P.[Code] AS VARCHAR) AS ProductCode,
        P.[Name] AS ProductName,
        P.[TamilName] AS ProductTName,
        P.[AlternativeName] AS ProductAltrName,
        P.[CatCode], P.[QtyTypeCode], P.[CalcBasedRateMast],
        Q.[ShortName] AS Qty,
        CAST(P.[Code] AS VARCHAR) + ' - ' + P.[Name] + ' - ' + P.[TamilName]
            + ' - SRATE: ' + CAST(R.[SellRate] AS VARCHAR) AS SearchName,
        (CASE
            WHEN ISNULL(P.[BarCode], '') = '' THEN
                'B' + REPLICATE('0', 5 - LEN(RTRIM(CAST(P.[Code] AS VARCHAR))))
                + RTRIM(CAST(P.[Code] AS VARCHAR))
            ELSE P.[BarCode]
         END) AS BarCode,
        R.[BuyRate] AS PurRate, R.[MRP], R.[SellRate],
        CAST(0 AS NUMERIC(12,2)) AS SellingMarginPer,
        CAST(0 AS NUMERIC(12,2)) AS DiscPer,
        CAST(0 AS NUMERIC(12,2)) AS DiscRate,
        CAST(ROUND(R.[SellRate] - R.[BuyRate], 2) AS NUMERIC(12,2)) AS ProfitAmt,
        CAST(ROUND((R.[SellRate] - R.[BuyRate]) * 0.50, 2) AS NUMERIC(12,2)) AS EmpProfitAmt,
        CAST(ROUND(R.[BuyRate] + ((R.[SellRate] - R.[BuyRate]) * 0.50), 2) AS NUMERIC(12,2)) AS EmpSellRate,
        CAST(ROUND((R.[SellRate] - R.[BuyRate]) * 0.75, 2) AS NUMERIC(12,2)) AS CustProfitAmt,
        CAST(ROUND(R.[BuyRate] + ((R.[SellRate] - R.[BuyRate]) * 0.75), 2) AS NUMERIC(12,2)) AS CustSellRate,
        P.[AllowRateChange],
        ISNULL(P.[BarCode2], '') AS BarCode2,
        ISNULL(P.[BarCode3], '') AS BarCode3,
        ISNULL(P.[BarCode4], '') AS BarCode4,
        ISNULL(P.[BarCode5], '') AS BarCode5,
        P.[MaintainStock], CAST(0 AS NUMERIC(12,2)) AS StockQty
    FROM [dbo].[Product] AS P
    INNER JOIN [dbo].[RateMaster] AS R ON P.[Code] = R.[ProductCode]
    INNER JOIN [dbo].[Quantity] AS Q ON P.[QtyTypeCode] = Q.[Code]
    WHERE ISNULL(P.[CalcBasedRateMast], '') = 'Y'
      AND ISNULL(P.[Active], '') = 'Y'

    UNION

    SELECT
        CAST(P.[Code] AS VARCHAR) AS ProductCode,
        P.[Name] AS ProductName,
        P.[TamilName] AS ProductTName,
        P.[AlternativeName] AS ProductAltrName,
        P.[CatCode], P.[QtyTypeCode], P.[CalcBasedRateMast],
        Q.[ShortName] AS Qty,
        CAST(P.[Code] AS VARCHAR) + ' - ' + P.[Name]
            + ' - MRP: ' + CAST(S.[MRP] AS VARCHAR) AS SearchName,
        (CASE
            WHEN ISNULL(P.[BarCode], '') = '' THEN
                'B' + REPLICATE('0', 5 - LEN(RTRIM(CAST(P.[Code] AS VARCHAR))))
                + RTRIM(CAST(P.[Code] AS VARCHAR))
            ELSE P.[BarCode]
         END) AS BarCode,
        S.[PurRate] AS PurRate,
        S.[MRP] AS MRP,
        S.[SellRate] AS SellRate,
        S.[SellingMarginPer] AS SellingMarginPer,
        S.[DiscPer] AS DiscPer,
        S.[DiscRate] AS DiscRate,
        CAST(ROUND(S.[SellRate] - S.[PurRate], 2) AS NUMERIC(12,2)) AS ProfitAmt,
        CAST(ROUND((S.[SellRate] - S.[PurRate]) * 0.50, 2) AS NUMERIC(12,2)) AS EmpProfitAmt,
        CAST(ROUND(S.[PurRate] + ((S.[SellRate] - S.[PurRate]) * 0.50), 2) AS NUMERIC(12,2)) AS EmpSellRate,
        CAST(ROUND((S.[SellRate] - S.[PurRate]) * 0.75, 2) AS NUMERIC(12,2)) AS CustProfitAmt,
        CAST(ROUND(S.[PurRate] + ((S.[SellRate] - S.[PurRate]) * 0.75), 2) AS NUMERIC(12,2)) AS CustSellRate,
        P.[AllowRateChange] AS AllowRateChange,
        ISNULL(P.[BarCode2], '') AS BarCode2,
        ISNULL(P.[BarCode3], '') AS BarCode3,
        ISNULL(P.[BarCode4], '') AS BarCode4,
        ISNULL(P.[BarCode5], '') AS BarCode5,
        P.[MaintainStock] AS MaintainStock,
        S.[StockQty] AS StockQty
    FROM [dbo].[Product] AS P
    INNER JOIN [dbo].[Stock] AS S ON P.[Code] = S.[ProductCode]
    INNER JOIN [dbo].[Quantity] AS Q ON P.[QtyTypeCode] = Q.[Code]
    WHERE ISNULL(P.[CalcBasedRateMast], '') <> 'Y'
      AND ISNULL(P.[Active], '') = 'Y'

    UNION

    SELECT
        CAST(P.[Code] AS VARCHAR) AS ProductCode,
        P.[Name] AS ProductName,
        P.[TamilName] AS ProductTName,
        P.[AlternativeName] AS ProductAltrName,
        P.[CatCode], P.[QtyTypeCode], P.[CalcBasedRateMast],
        Q.[ShortName] AS Qty,
        CAST(P.[Code] AS VARCHAR) + ' - ' + P.[Name] + ' - ' + P.[TamilName] AS SearchName,
        (CASE
            WHEN ISNULL(P.[BarCode], '') = '' THEN
                'B' + REPLICATE('0', 5 - LEN(RTRIM(CAST(P.[Code] AS VARCHAR))))
                + RTRIM(CAST(P.[Code] AS VARCHAR))
            ELSE P.[BarCode]
         END) AS BarCode,
        CAST(0 AS NUMERIC(12,2)) AS PurRate,
        CAST(0 AS NUMERIC(12,2)) AS MRP,
        CAST(0 AS NUMERIC(12,2)) AS SellRate,
        CAST(0 AS NUMERIC(12,2)) AS SellingMarginPer,
        CAST(0 AS NUMERIC(12,2)) AS DiscPer,
        CAST(0 AS NUMERIC(12,2)) AS DiscRate,
        CAST(0 AS NUMERIC(12,2)) AS ProfitAmt,
        CAST(0 AS NUMERIC(12,2)) AS EmpProfitAmt,
        CAST(0 AS NUMERIC(12,2)) AS EmpSellRate,
        CAST(0 AS NUMERIC(12,2)) AS CustProfitAmt,
        CAST(0 AS NUMERIC(12,2)) AS CustSellRate,
        P.[AllowRateChange] AS AllowRateChange,
        ISNULL(P.[BarCode2], '') AS BarCode2,
        ISNULL(P.[BarCode3], '') AS BarCode3,
        ISNULL(P.[BarCode4], '') AS BarCode4,
        ISNULL(P.[BarCode5], '') AS BarCode5,
        P.[MaintainStock] AS MaintainStock,
        CAST(0 AS NUMERIC(12,2)) AS StockQty
    FROM [dbo].[Product] AS P
    INNER JOIN [dbo].[Quantity] AS Q ON P.[QtyTypeCode] = Q.[Code]
    WHERE ISNULL(P.[Active], '') = 'Y'
      AND NOT EXISTS (SELECT 1 FROM [dbo].[RateMaster] AS R WHERE R.[ProductCode] = P.[Code])
      AND (
          ISNULL(P.[CalcBasedRateMast], '') = 'Y'
          OR NOT EXISTS (
              SELECT 1
              FROM [dbo].[Stock] AS S
              WHERE S.[ProductCode] = P.[Code]
          )
      );
END;
GO
