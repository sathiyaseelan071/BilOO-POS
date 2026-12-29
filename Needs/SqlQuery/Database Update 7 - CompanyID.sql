/*
    BilOO-POS company isolation migration

    Master tables are intentionally excluded. Transactional and stock tables receive CompanyID.
    The application sets SQL Server session context key "CompanyID" for every connection.
*/

SET NOCOUNT ON;

DECLARE @TableName SYSNAME;
DECLARE @SchemaName SYSNAME;
DECLARE @Sql NVARCHAR(MAX);
DECLARE @TriggerName SYSNAME;
DECLARE @JoinColumns NVARCHAR(MAX);

DECLARE table_cursor CURSOR LOCAL FAST_FORWARD FOR
SELECT s.name, t.name
FROM sys.tables AS t
INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
WHERE t.is_ms_shipped = 0
  AND t.name NOT IN (
      'RateMaster', 'Expenses', 'USER', 'Category', 'Quantity', 'Product', 'Vendor', 'Customer',
      'ExpenseMaster', 'PaymentType', 'ProgressStatusMaster',
      'VendorProductLink', 'StockAdjustmentReasonMaster'
  );

OPEN table_cursor;
FETCH NEXT FROM table_cursor INTO @SchemaName, @TableName;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM sys.columns AS c
        INNER JOIN sys.tables AS t ON t.object_id = c.object_id
        INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
        WHERE s.name = @SchemaName
          AND t.name = @TableName
          AND c.name = 'CompanyID'
    )
    BEGIN
        SET @Sql = N'ALTER TABLE [' + @SchemaName + N'].[' + @TableName +
                   N'] ADD [CompanyID] NCHAR(4) NOT NULL CONSTRAINT [DF_' +
                   @TableName + N'_CompanyID] DEFAULT(N''HEAD'');';
        EXEC(@Sql);
    END;
    ELSE
    BEGIN
        SET @Sql = N'ALTER TABLE [' + @SchemaName + N'].[' + @TableName +
                   N'] ALTER COLUMN [CompanyID] NCHAR(4) NOT NULL;';
        EXEC(@Sql);
    END;

    SET @Sql = N'IF NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N''' + @SchemaName + N'.' + @TableName + N''')
          AND name = N''CK_' + @TableName + '_CompanyID''
    )
    ALTER TABLE [' + @SchemaName + N'].[' + @TableName +
    N'] ADD CONSTRAINT [CK_' + @TableName + N'_CompanyID]
        CHECK ([CompanyID] IS NOT NULL AND LEN(RTRIM([CompanyID])) = 4);';
    EXEC(@Sql);

    SET @JoinColumns = NULL;
    SELECT @JoinColumns = STRING_AGG(
        N't.[' + c.name + N'] = i.[' + c.name + N']',
        N' AND '
    )
    FROM sys.key_constraints AS kc
    INNER JOIN sys.tables AS t ON t.object_id = kc.parent_object_id
    INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
    INNER JOIN sys.index_columns AS ic
        ON ic.object_id = t.object_id
       AND ic.index_id = kc.unique_index_id
    INNER JOIN sys.columns AS c
        ON c.object_id = ic.object_id
       AND c.column_id = ic.column_id
    WHERE s.name = @SchemaName
      AND t.name = @TableName
      AND kc.type = 'PK';

    IF @JoinColumns IS NOT NULL
    BEGIN
        SET @TriggerName = N'TR_' + @TableName + N'_SetCompanyID';

        IF OBJECT_ID(QUOTENAME(@SchemaName) + N'.' + QUOTENAME(@TriggerName), 'TR') IS NOT NULL
        BEGIN
            SET @Sql = N'DROP TRIGGER [' + @SchemaName + N'].[' + @TriggerName + N'];';
            EXEC(@Sql);
        END;

        SET @Sql =
            N'CREATE TRIGGER [' + @SchemaName + N'].[' + @TriggerName + N'] ' +
            N'ON [' + @SchemaName + N'].[' + @TableName + N'] ' +
            N'AFTER INSERT AS ' +
            N'BEGIN ' +
            N' SET NOCOUNT ON; ' +
            N' DECLARE @CompanyID NCHAR(4) = CONVERT(NCHAR(4), SESSION_CONTEXT(N''CompanyID'')); ' +
            N' IF @CompanyID IS NULL SET @CompanyID = N''HEAD''; ' +
            N' IF LEN(RTRIM(@CompanyID)) <> 4 THROW 50001, ''CompanyID must contain exactly four characters.'', 1; ' +
            N' UPDATE t SET t.[CompanyID] = @CompanyID ' +
            N' FROM [' + @SchemaName + N'].[' + @TableName + N'] AS t ' +
            N' INNER JOIN inserted AS i ON ' + @JoinColumns + N'; ' +
            N'END;';
        EXEC(@Sql);
    END;

    FETCH NEXT FROM table_cursor INTO @SchemaName, @TableName;
END;

CLOSE table_cursor;
DEALLOCATE table_cursor;
GO



--ALTER TABLE [dbo].[BillNoDetails]
--DROP CONSTRAINT [CK_BillNoDetails_CompanyID];

--ALTER TABLE [dbo].[BillNoDetails]
--DROP COLUMN [CompanyID];


