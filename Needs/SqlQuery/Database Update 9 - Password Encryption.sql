/*
    User passwords are encrypted by BilOO-POS using reversible AES encryption.
    Existing plain-text passwords remain readable and are encrypted when a user is next saved.
*/

SET NOCOUNT ON;

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[User]')
      AND name = 'Password'
      AND max_length < 510
)
BEGIN
    ALTER TABLE [dbo].[User]
        ALTER COLUMN [Password] VARCHAR(510) NULL;
END;

GO

ALTER PROC [dbo].[SpSaveUser]
(
    @Name VARCHAR(100),
    @Password VARCHAR(510),
    @Active VARCHAR(50),
    @CreatedBy INT,
    @LastUpdatedBy INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Code INT =
        (SELECT ISNULL(MAX([Code]), 0) + 1 FROM [dbo].[User]);

    INSERT [dbo].[User]
    (
        [Code], [Name], [Password], [Active],
        [CreatedBy], [CreatedDateTime], [LastUpdatedBy], [LastUpdatedDateTime]
    )
    VALUES
    (
        @Code, @Name, @Password, @Active,
        @CreatedBy, GETDATE(), @LastUpdatedBy, GETDATE()
    );
END;
GO

ALTER PROC [dbo].[SpUpdateUser]
(
    @Code INT,
    @Name VARCHAR(100),
    @Password VARCHAR(510),
    @Active VARCHAR(50),
    @LastUpdatedBy INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[User]
    SET [Name] = @Name,
        [Password] = @Password,
        [Active] = @Active,
        [LastUpdatedBy] = @LastUpdatedBy,
        [LastUpdatedDateTime] = GETDATE()
    WHERE [Code] = @Code;
END;
GO
