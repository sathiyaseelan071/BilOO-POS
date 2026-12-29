/*
    Bill counter selection is fixed by the computer IPv4 address.
    Configure IPV4Address for CounterID 1 and 2 before use.
*/

SET NOCOUNT ON;

IF OBJECT_ID(N'[dbo].[BillCounterMaster]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BillCounterMaster]
    (
        [CounterID] INT NOT NULL PRIMARY KEY,
        [CounterName] VARCHAR(100) NOT NULL,
        [IPV4Address] VARCHAR(15) NULL,
        [Active] CHAR(1) NOT NULL CONSTRAINT [DF_BillCounterMaster_Active] DEFAULT ('Y'),
    );
END;

IF EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE [parent_object_id] = OBJECT_ID(N'[dbo].[BillCounterMaster]')
      AND [name] = 'UQ_BillCounterMaster_IPV4Address'
)
    ALTER TABLE [dbo].[BillCounterMaster]
        DROP CONSTRAINT [UQ_BillCounterMaster_IPV4Address];

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE [object_id] = OBJECT_ID(N'[dbo].[BillCounterMaster]')
      AND [name] = 'IX_BillCounterMaster_IPV4Address'
)
    CREATE UNIQUE INDEX [IX_BillCounterMaster_IPV4Address]
        ON [dbo].[BillCounterMaster] ([IPV4Address])
        WHERE [IPV4Address] IS NOT NULL;

IF NOT EXISTS (SELECT 1 FROM [dbo].[BillCounterMaster] WHERE [CounterID] = 1)
    INSERT [dbo].[BillCounterMaster] ([CounterID], [CounterName], [IPV4Address])
    VALUES (1, 'Bill Counter 1', NULL);

IF NOT EXISTS (SELECT 1 FROM [dbo].[BillCounterMaster] WHERE [CounterID] = 2)
    INSERT [dbo].[BillCounterMaster] ([CounterID], [CounterName], [IPV4Address])
    VALUES (2, 'Bill Counter 2', NULL);

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[BillNoDetails]')
      AND name = 'CompanyID'
)
    EXEC(N'ALTER TABLE [dbo].[BillNoDetails]
            ADD [CompanyID] NCHAR(4) NOT NULL
                CONSTRAINT [DF_BillNoDetails_CompanyID] DEFAULT (N''HEAD'');');
ELSE
BEGIN
    EXEC(N'UPDATE [dbo].[BillNoDetails]
            SET [CompanyID] = N''HEAD''
            WHERE [CompanyID] IS NULL;

            ALTER TABLE [dbo].[BillNoDetails]
                ALTER COLUMN [CompanyID] NCHAR(4) NOT NULL;');
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[BillNoDetails]')
      AND name = 'CounterID'
)
    ALTER TABLE [dbo].[BillNoDetails]
        ADD [CounterID] INT NOT NULL CONSTRAINT [DF_BillNoDetails_CounterID] DEFAULT (1);

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[Sales]')
      AND name = 'CounterID'
)
    ALTER TABLE [dbo].[Sales]
        ADD [CounterID] INT NOT NULL CONSTRAINT [DF_Sales_CounterID] DEFAULT (1);

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[SalesTransaction]')
      AND name = 'CounterID'
)
    ALTER TABLE [dbo].[SalesTransaction]
        ADD [CounterID] INT NOT NULL CONSTRAINT [DF_SalesTransaction_CounterID] DEFAULT (1);

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[PaymentDetails]')
      AND name = 'CounterID'
)
    ALTER TABLE [dbo].[PaymentDetails]
        ADD [CounterID] INT NOT NULL CONSTRAINT [DF_PaymentDetails_CounterID] DEFAULT (1);

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_BillNoDetails_BillCounterMaster'
)
    ALTER TABLE [dbo].[BillNoDetails]
        ADD CONSTRAINT [FK_BillNoDetails_BillCounterMaster]
        FOREIGN KEY ([CounterID]) REFERENCES [dbo].[BillCounterMaster] ([CounterID]);

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_Sales_BillCounterMaster'
)
    ALTER TABLE [dbo].[Sales]
        ADD CONSTRAINT [FK_Sales_BillCounterMaster]
        FOREIGN KEY ([CounterID]) REFERENCES [dbo].[BillCounterMaster] ([CounterID]);

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_SalesTransaction_BillCounterMaster'
)
    ALTER TABLE [dbo].[SalesTransaction]
        ADD CONSTRAINT [FK_SalesTransaction_BillCounterMaster]
        FOREIGN KEY ([CounterID]) REFERENCES [dbo].[BillCounterMaster] ([CounterID]);

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_PaymentDetails_BillCounterMaster'
)
    ALTER TABLE [dbo].[PaymentDetails]
        ADD CONSTRAINT [FK_PaymentDetails_BillCounterMaster]
        FOREIGN KEY ([CounterID]) REFERENCES [dbo].[BillCounterMaster] ([CounterID]);

DECLARE @OldUniqueName SYSNAME;
DECLARE @OldUniqueIsConstraint BIT;
DECLARE @DropSql NVARCHAR(MAX);

SELECT TOP (1)
    @OldUniqueName = i.[name],
    @OldUniqueIsConstraint = i.[is_unique_constraint]
FROM sys.indexes AS i
INNER JOIN sys.index_columns AS ic
    ON ic.[object_id] = i.[object_id]
   AND ic.[index_id] = i.[index_id]
INNER JOIN sys.columns AS c
    ON c.[object_id] = ic.[object_id]
   AND c.[column_id] = ic.[column_id]
WHERE i.[object_id] = OBJECT_ID(N'[dbo].[BillNoDetails]')
  AND i.[is_unique] = 1
  AND i.[is_primary_key] = 0
  AND i.[type] > 0
GROUP BY i.[name], i.[is_unique_constraint]
HAVING COUNT(*) = 1
   AND MAX(CASE WHEN c.[name] = 'BilledDate' THEN 1 ELSE 0 END) = 1;

IF @OldUniqueName IS NOT NULL
BEGIN
    IF @OldUniqueIsConstraint = 1
        SET @DropSql = N'ALTER TABLE [dbo].[BillNoDetails] DROP CONSTRAINT [' +
                       @OldUniqueName + N'];';
    ELSE
        SET @DropSql = N'DROP INDEX [' + @OldUniqueName +
                       N'] ON [dbo].[BillNoDetails];';

    EXEC(@DropSql);
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE [object_id] = OBJECT_ID(N'[dbo].[BillNoDetails]')
      AND [name] = 'UQ_BillNoDetails_Date_Counter_Company'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_BillNoDetails_Date_Counter_Company]
        ON [dbo].[BillNoDetails] ([BilledDate], [CounterID], [CompanyID]);
END;

GO

ALTER PROC [dbo].[SpSaveSale]
(
    @UDT_Sales UDT_Sales READONLY,
    @UDT_Transaction UDT_Transaction READONLY,
    @UDT_PaymentDetails UDT_PaymentDetails READONLY,
    @CounterID INT,
    @BILLNO INT OUTPUT
)
AS
BEGIN TRAN;

SET NOCOUNT ON;

BEGIN TRY
    DECLARE @CompanyID NCHAR(4) =
        CONVERT(NCHAR(4), SESSION_CONTEXT(N'CompanyID'));

    IF @CompanyID IS NULL
        SET @CompanyID = N'HEAD';

    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[BillCounterMaster]
        WHERE [CounterID] = @CounterID AND ISNULL([Active], 'Y') = 'Y'
    )
        THROW 50002, 'Invalid or inactive bill counter.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[BillNoDetails]
        WHERE [BilledDate] = CAST(GETDATE() AS DATE)
          AND [CounterID] = @CounterID
          AND [CompanyID] = @CompanyID
    )
        INSERT [dbo].[BillNoDetails] ([BillNo], [BilledDate], [CounterID], [CompanyID])
        VALUES (101, CAST(GETDATE() AS DATE), @CounterID, @CompanyID);
    ELSE
        UPDATE [dbo].[BillNoDetails]
        SET [BillNo] = [BillNo] + 1
        WHERE [BilledDate] = CAST(GETDATE() AS DATE)
          AND [CounterID] = @CounterID
          AND [CompanyID] = @CompanyID;

    SET @BILLNO = (
        SELECT [BillNo]
        FROM [dbo].[BillNoDetails]
        WHERE [BilledDate] = CAST(GETDATE() AS DATE)
          AND [CounterID] = @CounterID
          AND [CompanyID] = @CompanyID
    );

    INSERT [dbo].[Sales]
    (
        [BillNo], [BilledDate], [CounterID], [ProductCode], [Qty], [Unit],
        [SellRate], [Amount], [DiscPercent], [DiscAmount], [TotAmount], [MRP],
        [TotDiscAmtFROMMRP], [BilledBy], [BilledDateTime], [PurAmount],
        [ProfitAmount], [DiscCustCode], [DiscEmpCode], [IsDefective]
    )
    SELECT
        @BILLNO, CAST(GETDATE() AS DATE), @CounterID, [ProductCode], [Qty],
        [Unit], [SellRate], [Amount], [DiscPercent], [DiscAmount], [TotAmount],
        [MRP], [TotDiscAmtFROMMRP], [BilledBy], GETDATE(), [PurAmount],
        [ProfitAmount], [DiscCustCode], [DiscEmpCode], [IsDefective]
    FROM @UDT_Sales;

    UPDATE S
    SET S.[StockQty] = ISNULL(S.[StockQty], 0) - ISNULL(U.[Qty], 0)
    FROM [dbo].[Stock] AS S
    INNER JOIN @UDT_Sales AS U
        ON S.[ProductCode] = U.[ProductCode] AND S.[MRP] = U.[MRP]
    INNER JOIN [dbo].[Product] AS P
        ON P.[Code] = S.[ProductCode]
    WHERE ISNULL(P.[MaintainStock], '') = 'Y';

    INSERT [dbo].[SalesTransaction]
    (
        [BillNo], [BilledDate], [CounterID], [TotAmount], [DiscPercent],
        [DiscAmount], [GrossAmount], [RoundOffAmount], [NetAmount], [BilledBy],
        [BilledDateTime], [PrintTotMRP], [PrintTotDiscMRP], [TotProfitAmount]
    )
    SELECT
        @BILLNO, CAST(GETDATE() AS DATE), @CounterID, [TotAmount],
        [DiscPercent], [DiscAmount], [GrossAmount], [RoundOffAmount],
        [NetAmount], [BilledBy], GETDATE(), [PrintTotMRP], [PrintTotDiscMRP],
        [TotProfitAmount]
    FROM @UDT_Transaction;

    INSERT [dbo].[PaymentDetails]
    (
        [BillNo], [BilledDate], [CounterID], [PaymentType], [Amount],
        [BilledBy], [BilledDateTime]
    )
    SELECT
        @BILLNO, CAST(GETDATE() AS DATE), @CounterID, [PaymentType], [Amount],
        [BilledBy], GETDATE()
    FROM @UDT_PaymentDetails;

    DECLARE @TranNo INT =
        (SELECT ISNULL(MAX([TranNo]), 0) + 1 FROM [dbo].[CustomerCreditDebitNote]);

    INSERT [dbo].[CustomerCreditDebitNote]
    (
        [TranNo], [TranDate], [CustomerCode], [TransType], [BillNo], [BillDate],
        [Amount], [PaymentType], [Remarks], [UpdatedBy], [UpdatedDate]
    )
    SELECT
        @TranNo, GETDATE(), [CustomerCode], 'D', @BILLNO, CAST(GETDATE() AS DATE),
        [Amount], [PaymentType], 'RECORD FROM POS', [BilledBy], GETDATE()
    FROM @UDT_PaymentDetails
    WHERE [PaymentType] = 'T';

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;
GO

ALTER PROC [dbo].[SpGetPrintData]
(
    @BillNo INT,
    @BilledDate DATE,
    @CounterID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(ROW_NUMBER() OVER (ORDER BY S.[SNo]) AS VARCHAR) AS [SNo],
        CAST(S.[BillNo] AS VARCHAR) AS [BillNo],
        FORMAT(S.[BilledDateTime], 'dd-MMM-yyyy hh:mm tt') AS [BilledDateTime],
        CASE WHEN ISNULL(P.[TamilName], '') <> '' THEN P.[TamilName] ELSE P.[Name] END AS [Item],
        CAST([Qty] AS VARCHAR) + Unit AS [Qty],
        CAST([SellRate] AS VARCHAR) AS [SellRate],
        CAST(S.[TotAmount] AS VARCHAR) AS [Amount],
        CAST(T.[TotAmount] AS VARCHAR) AS [TotAmount],
        CAST(T.[DiscPercent] AS VARCHAR) AS [DiscPercent],
        CAST(T.[DiscAmount] AS VARCHAR) AS [DiscAmount],
        CAST(T.[GrossAmount] AS VARCHAR) AS [GrossAmount],
        CAST(T.[RoundOffAmount] AS VARCHAR) AS [RoundOffAmount],
        CAST(T.[NetAmount] AS VARCHAR) AS [NetAmount],
        CAST(S.[MRP] AS VARCHAR) AS [MRP],
        CAST(S.[TotDiscAmtFromMRP] AS VARCHAR) AS [TotDiscAmtFromMRP],
        CAST(T.[PrintTotMRP] AS VARCHAR) AS [PrintTotMRP],
        CAST(T.[PrintTotDiscMRP] AS VARCHAR) AS [PrintTotDiscMRP]
    FROM [dbo].[Sales] AS S
    LEFT JOIN [dbo].[Product] AS P ON P.[Code] = S.[ProductCode]
    INNER JOIN [dbo].[SalesTransaction] AS T
        ON T.[BillNo] = S.[BillNo]
       AND T.[BilledDate] = S.[BilledDate]
       AND T.[CounterID] = S.[CounterID]
    WHERE S.[BillNo] = @BillNo
      AND S.[BilledDate] = @BilledDate
      AND S.[CounterID] = @CounterID
      AND ISNULL(S.[BillStatus], '') NOT IN ('C', 'D')
      AND ISNULL(T.[BillStatus], '') <> 'C';
END;
GO

/*
    Update these two rows with the actual static IPv4 address of each computer:
    UPDATE [dbo].[BillCounterMaster] SET [IPV4Address] = '192.168.1.10' WHERE [CounterID] = 1;
    UPDATE [dbo].[BillCounterMaster] SET [IPV4Address] = '192.168.1.11' WHERE [CounterID] = 2;
*/
