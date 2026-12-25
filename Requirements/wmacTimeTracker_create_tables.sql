--=================================================================================--
-- CREATE DATABASE AND TABLES
-- Database: wmac_widgets (matches the application's configured catalog)
-- Tables: dbo.TimeTracker, dbo.Projects, dbo.Clients, dbo.Contacts,
--         dbo.ErrorLog, dbo.BenfordsCurve
-- Run this entire script in SQL Server Management Studio (SSMS).
--=================================================================================--

USE [master];
GO

IF DB_ID(N'wmac_widgets') IS NULL
BEGIN
	CREATE DATABASE [wmac_widgets];
	PRINT 'Created database: wmac_widgets';
END;
GO

USE [wmac_widgets];
GO

DECLARE 
	@COLUMN_NAME 		VARCHAR(128),
	@COLUMN_TYPE 		VARCHAR(128),
	@COLUMN_LENGTH 		SMALLINT,
	@COLUMN_PRECISION 	SMALLINT,
	@COLUMN_SCALE	 	SMALLINT,
	@COLUMN_IS_IDENTITY	SMALLINT,
	@COLUMN_IS_NULLABLE	SMALLINT,
	@COLUMN_VALID		INT = 1,
	@LOOP_K				INT = 1,
	@MSG				VARCHAR(8000)

--=================================================================================--
--========================== TimeTracker TABLE ================================--
--=================================================================================--

IF OBJECT_ID('dbo.TimeTracker') IS NOT NULL
	BEGIN
	
	PRINT 'Table exists: dbo.TimeTracker'
	
	SELECT
		@COLUMN_VALID	= 1,
		@LOOP_K			= 1

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_0') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_0
	END

	SELECT 
		c.name as [col_name],
		c.column_id,
		t.name as [type_name],
		c.max_length,
		c.precision as [precision],
		c.scale as [scale],
		c.is_identity,
		c.is_nullable
	INTO #TEMP_COLUMN_CHECK_0
	FROM sys.all_columns c
		JOIN sys.systypes t on c.system_type_id = t.xtype
		JOIN sys.all_objects o on c.object_id = o.object_id
	WHERE
		o.object_id = object_id('TimeTracker')
	ORDER BY c.column_id

	SELECT
		@COLUMN_NAME = [col_name], 
		@COLUMN_TYPE = [type_name], 
		@COLUMN_LENGTH = max_length, 
		@COLUMN_PRECISION = [precision],
		@COLUMN_SCALE = [scale], 
		@COLUMN_IS_IDENTITY = is_identity, 
		@COLUMN_IS_NULLABLE = is_nullable 
	FROM #TEMP_COLUMN_CHECK_0
	WHERE column_id = @LOOP_K

	WHILE (@@ROWCOUNT > 0)
		BEGIN
		
		IF (@COLUMN_NAME = 'ID')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 1 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ID in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'EntryDate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'datetime' OR
				@COLUMN_LENGTH != 8 OR
				@COLUMN_PRECISION != 23 OR
				@COLUMN_SCALE != 3 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column EntryDate in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Duration')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'decimal' OR
				@COLUMN_LENGTH != 9 OR
				@COLUMN_PRECISION != 18 OR
				@COLUMN_SCALE != 4 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Duration in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ProjectKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ProjectKey in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ClientKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ClientKey in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ContactKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ContactKey in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Entry')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 8000 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Entry in table TimeTracker is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Billable')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'bit' OR
				@COLUMN_LENGTH != 1 OR
				@COLUMN_PRECISION != 1 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Billable in table TimeTracker is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'AspNetUserId')
			BEGIN
			
			IF (
				(@COLUMN_TYPE = 'nvarchar' OR @COLUMN_TYPE = 'sysname') AND
				@COLUMN_LENGTH != 256 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column AspNetUserId in table TimeTracker is invalid'
				
				GOTO Terminate_script
			END			
		END

		SET @LOOP_K = @LOOP_K +1

		SELECT
			@COLUMN_NAME = [col_name], 
			@COLUMN_TYPE = [type_name], 
			@COLUMN_LENGTH = max_length, 
			@COLUMN_PRECISION = [precision], 
			@COLUMN_SCALE = [scale],
			@COLUMN_IS_IDENTITY = is_identity, 
			@COLUMN_IS_NULLABLE = is_nullable 
		FROM #TEMP_COLUMN_CHECK_0
		WHERE column_id = @LOOP_K
	END

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_0') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_0
	END
END
ELSE
	BEGIN

	CREATE TABLE [dbo].[TimeTracker]
	(
		[ID] INT IDENTITY (1,1) PRIMARY KEY,
		[EntryDate] DATETIME NOT NULL DEFAULT GETDATE(),
		[Duration] DECIMAL(18,4) NOT NULL,
		[ProjectKey] INT NOT NULL,
		[ClientKey] INT NOT NULL,
		[ContactKey] INT NOT NULL,
		[Entry] VARCHAR(8000) NOT NULL,
		[Billable] bit NOT NULL,
		[AspNetUserId] NVARCHAR(128) NOT NULL
	)

	GRANT DELETE, INSERT, REFERENCES, SELECT, UPDATE ON [dbo].[TimeTracker] TO PUBLIC
	
	PRINT 'Added New Table: dbo.TimeTracker'
END

--=================================================================================--
--========================== Projects TABLE ================================--
--=================================================================================--

IF OBJECT_ID('dbo.Projects') IS NOT NULL
	BEGIN
	
	PRINT 'Table exists: dbo.Projects'
	
	SELECT
		@COLUMN_VALID	= 1,
		@LOOP_K			= 1

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_1') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_1
	END

	SELECT 
		c.name as [col_name],
		c.column_id,
		t.name as [type_name],
		c.max_length,
		c.precision as [precision],
		c.scale as [scale],
		c.is_identity,
		c.is_nullable
	INTO #TEMP_COLUMN_CHECK_1
	FROM sys.all_columns c
		JOIN sys.systypes t on c.system_type_id = t.xtype
		JOIN sys.all_objects o on c.object_id = o.object_id
	WHERE
		o.object_id = object_id('Projects')
	ORDER BY c.column_id

	SELECT
		@COLUMN_NAME = [col_name], 
		@COLUMN_TYPE = [type_name], 
		@COLUMN_LENGTH = max_length, 
		@COLUMN_PRECISION = [precision], 
		@COLUMN_SCALE = [scale], 
		@COLUMN_IS_IDENTITY = is_identity, 
		@COLUMN_IS_NULLABLE = is_nullable 
	FROM #TEMP_COLUMN_CHECK_1
	WHERE column_id = @LOOP_K

	WHILE (@@ROWCOUNT > 0)
		BEGIN
		
		IF (@COLUMN_NAME = 'ID')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 1 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ID in table Projects is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'CreateDate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'datetime' OR
				@COLUMN_LENGTH != 8 OR
				@COLUMN_PRECISION != 23 OR
				@COLUMN_SCALE != 3 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column CreateDate in table Projects is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'CompleteDate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'datetime' OR
				@COLUMN_LENGTH != 8 OR
				@COLUMN_PRECISION != 23 OR
				@COLUMN_SCALE != 3 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column CompleteDate in table Projects is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ProjectName')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 8000 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ProjectName in table Projects is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Rate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'decimal' OR
				@COLUMN_LENGTH != 9 OR
				@COLUMN_PRECISION != 18 OR
				@COLUMN_SCALE != 4 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Rate in table Projects is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Multiplier')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'decimal' OR
				@COLUMN_LENGTH != 9 OR
				@COLUMN_PRECISION != 18 OR
				@COLUMN_SCALE != 4 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Multiplier in table Projects is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ClientKey')
			BEGIN

			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				PRINT 'Error: Column ClientKey in table Projects is invalid'
				GOTO Terminate_script
			END
		END
		ELSE IF (@COLUMN_NAME = 'AspNetUserId')
			BEGIN

			IF (
				(@COLUMN_TYPE = 'nvarchar' OR @COLUMN_TYPE = 'sysname') AND
				@COLUMN_LENGTH != 256 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN

				PRINT ''; 				
				PRINT 'Error: Column AspNetUserId in table Projects is invalid'

				GOTO Terminate_script
			END			
		END

		SET @LOOP_K = @LOOP_K +1

		SELECT
			@COLUMN_NAME = [col_name], 
			@COLUMN_TYPE = [type_name], 
			@COLUMN_LENGTH = max_length, 
			@COLUMN_PRECISION = [precision], 
			@COLUMN_SCALE = [scale],
			@COLUMN_IS_IDENTITY = is_identity, 
			@COLUMN_IS_NULLABLE = is_nullable 
		FROM #TEMP_COLUMN_CHECK_1
		WHERE column_id = @LOOP_K
	END

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_1') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_1
	END
END
ELSE
	BEGIN

	CREATE TABLE [dbo].[Projects]
	(
		[ID] INT IDENTITY (1,1) PRIMARY KEY,
		[CreateDate] DATETIME NOT NULL DEFAULT GETDATE(),
		[CompleteDate] DATETIME NULL,
		[ProjectName] VARCHAR(8000) NOT NULL,
		[Rate] decimal(18,4) NULL,
		[Multiplier] decimal(18,4) NULL,
		[ClientKey] INT NULL,
		[AspNetUserId] NVARCHAR(128) NOT NULL
	)

	GRANT DELETE, INSERT, REFERENCES, SELECT, UPDATE ON [dbo].[Projects] TO PUBLIC
	
	PRINT 'Added New Table: dbo.Projects'
END

IF COL_LENGTH(N'dbo.Projects', N'ClientKey') IS NULL
BEGIN
	ALTER TABLE [dbo].[Projects] ADD [ClientKey] INT NULL;
	PRINT 'Added dbo.Projects.ClientKey';
END;

--=================================================================================--
--========================== Clients TABLE ================================--
--=================================================================================--

IF OBJECT_ID('dbo.Clients') IS NOT NULL
	BEGIN
	
	PRINT 'Table exists: dbo.Clients'
	
	SELECT
		@COLUMN_VALID	= 1,
		@LOOP_K			= 1

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_2') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_2
	END

	SELECT 
		c.name as [col_name],
		c.column_id,
		t.name as [type_name],
		c.max_length,
		c.precision as [precision],
		c.scale as [scale],
		c.is_identity,
		c.is_nullable
	INTO #TEMP_COLUMN_CHECK_2
	FROM sys.all_columns c
		JOIN sys.systypes t on c.system_type_id = t.xtype
		JOIN sys.all_objects o on c.object_id = o.object_id
	WHERE
		o.object_id = object_id('Clients')
	ORDER BY c.column_id

	SELECT
		@COLUMN_NAME = [col_name], 
		@COLUMN_TYPE = [type_name], 
		@COLUMN_LENGTH = max_length, 
		@COLUMN_PRECISION = [precision], 
		@COLUMN_SCALE = [scale], 
		@COLUMN_IS_IDENTITY = is_identity, 
		@COLUMN_IS_NULLABLE = is_nullable 
	FROM #TEMP_COLUMN_CHECK_2
	WHERE column_id = @LOOP_K

	WHILE (@@ROWCOUNT > 0)
		BEGIN
		
		IF (@COLUMN_NAME = 'ID')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 1 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ID in table Clients is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'CreateDate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'datetime' OR
				@COLUMN_LENGTH != 8 OR
				@COLUMN_PRECISION != 23 OR
				@COLUMN_SCALE != 3 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column CreateDate in table Clients is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ClientName')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 250 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ClientName in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Address1')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 100 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Address1 in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Address2')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 100 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Address2 in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'City')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 150 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column City in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'State')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 150 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column State in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ZipCode')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 15 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ZipCode in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Country')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 150 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Country in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Phone')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 20 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Phone in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Fax')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 20 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Fax in table Clients is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'AspNetUserId')
			BEGIN
			
			IF (
				(@COLUMN_TYPE = 'nvarchar' OR @COLUMN_TYPE = 'sysname') AND
				@COLUMN_LENGTH != 256 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column AspNetUserId in table Clients is invalid'
				
				GOTO Terminate_script
			END			
		END

		SET @LOOP_K = @LOOP_K +1

		SELECT
			@COLUMN_NAME = [col_name], 
			@COLUMN_TYPE = [type_name], 
			@COLUMN_LENGTH = max_length, 
			@COLUMN_PRECISION = [precision], 
			@COLUMN_SCALE = [scale], 
			@COLUMN_IS_IDENTITY = is_identity, 
			@COLUMN_IS_NULLABLE = is_nullable 
		FROM #TEMP_COLUMN_CHECK_2
		WHERE column_id = @LOOP_K
	END

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_2') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_2
	END
END
ELSE
	BEGIN

	CREATE TABLE [dbo].[Clients]
	(
		[ID] INT IDENTITY (1,1) PRIMARY KEY,
		[CreateDate] DATETIME NOT NULL DEFAULT GETDATE(),
		[ClientName] VARCHAR(250) NOT NULL,
		[Address1] VARCHAR(100) NULL,
		[Address2] VARCHAR(100) NULL,
		[City] VARCHAR(150) NULL,
		[State] VARCHAR(150) NULL,
		[ZipCode] VARCHAR(15) NULL,
		[Country] VARCHAR(150) NULL,
		[Phone] VARCHAR(20) NULL,
		[Fax] VARCHAR(20) NULL,
		[AspNetUserId] NVARCHAR(128) NOT NULL
	)

	GRANT DELETE, INSERT, REFERENCES, SELECT, UPDATE ON [dbo].[Clients] TO PUBLIC
	
	PRINT 'Added New Table: dbo.Clients'
END

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Projects_Clients' AND parent_object_id = OBJECT_ID(N'dbo.Projects'))
BEGIN
	ALTER TABLE [dbo].[Projects] WITH CHECK
	ADD CONSTRAINT [FK_Projects_Clients] FOREIGN KEY ([ClientKey]) REFERENCES [dbo].[Clients]([ID]);
END;

--=================================================================================--
--========================== Contacts TABLE ================================--
--=================================================================================--

IF OBJECT_ID('dbo.Contacts') IS NOT NULL
	BEGIN
	
	PRINT 'Table exists: dbo.Contacts'
	
	SELECT
		@COLUMN_VALID	= 1,
		@LOOP_K			= 1

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_3') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_3
	END

	SELECT 
		c.name as [col_name],
		c.column_id,
		t.name as [type_name],
		c.max_length,
		c.precision as [precision],
		c.scale as [scale],
		c.is_identity,
		c.is_nullable
	INTO #TEMP_COLUMN_CHECK_3
	FROM sys.all_columns c
		JOIN sys.systypes t on c.system_type_id = t.xtype
		JOIN sys.all_objects o on c.object_id = o.object_id
	WHERE
		o.object_id = object_id('Contacts')
	ORDER BY c.column_id

	SELECT
		@COLUMN_NAME = [col_name], 
		@COLUMN_TYPE = [type_name], 
		@COLUMN_LENGTH = max_length, 
		@COLUMN_PRECISION = [precision], 
		@COLUMN_SCALE = [scale], 
		@COLUMN_IS_IDENTITY = is_identity, 
		@COLUMN_IS_NULLABLE = is_nullable 
	FROM #TEMP_COLUMN_CHECK_3
	WHERE column_id = @LOOP_K

	WHILE (@@ROWCOUNT > 0)
		BEGIN
		
		IF (@COLUMN_NAME = 'ID')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 1 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ID in table Contacts is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'CreateDate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'datetime' OR
				@COLUMN_LENGTH != 8 OR
				@COLUMN_PRECISION != 23 OR
				@COLUMN_SCALE != 3 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column CreateDate in table Contacts is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'PrefixKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column PrefixKey in table Contacts is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'FirstName')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 50 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column FirstName in table Contacts is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'MiddleName')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 50 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column MiddleName in table Contacts is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'LastName')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 50 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column LastName in table Contacts is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'SuffixKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column SuffixKey in table Contacts is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'GenderKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column GenderKey in table Contacts is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'ClientKey')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ClientKey in table Contacts is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'AspNetUserId')
			BEGIN
			
			IF (
				(@COLUMN_TYPE = 'nvarchar' OR @COLUMN_TYPE = 'sysname') AND
				@COLUMN_LENGTH != 256 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column AspNetUserId in table Contacts is invalid'
				
				GOTO Terminate_script
			END			
		END

		SET @LOOP_K = @LOOP_K +1

		SELECT
			@COLUMN_NAME = [col_name], 
			@COLUMN_TYPE = [type_name], 
			@COLUMN_LENGTH = max_length, 
			@COLUMN_PRECISION = [precision], 
			@COLUMN_SCALE = [scale],
			@COLUMN_IS_IDENTITY = is_identity, 
			@COLUMN_IS_NULLABLE = is_nullable 
		FROM #TEMP_COLUMN_CHECK_3
		WHERE column_id = @LOOP_K
	END

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_3') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_3
	END
END
ELSE
	BEGIN

	CREATE TABLE [dbo].[Contacts]
	(
		[ID] INT IDENTITY (1,1) PRIMARY KEY,
		[CreateDate] DATETIME NOT NULL DEFAULT GETDATE(),
		[PrefixKey] INT NULL,
		[FirstName] VARCHAR(50) NOT NULL,
		[MiddleName] VARCHAR(50) NULL,
		[LastName] VARCHAR(50) NOT NULL,
		[SuffixKey] INT NULL,
		[GenderKey] INT NULL,
		[ClientKey] INT NOT NULL,
		[AspNetUserId] NVARCHAR(128) NOT NULL
	)

	GRANT DELETE, INSERT, REFERENCES, SELECT, UPDATE ON [dbo].[Contacts] TO PUBLIC
	
	PRINT 'Added New Table: dbo.Contacts'
END

--=================================================================================--
--========================== ErrorLog TABLE ================================--
--=================================================================================--

IF OBJECT_ID('dbo.ErrorLog') IS NOT NULL
	BEGIN
	
	PRINT 'Table exists: dbo.ErrorLog'
	
	SELECT
		@COLUMN_VALID	= 1,
		@LOOP_K			= 1

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_4') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_4
	END

	SELECT 
		c.name as [col_name],
		c.column_id,
		t.name as [type_name],
		c.max_length,
		c.precision as [precision],
		c.scale as [scale],
		c.is_identity,
		c.is_nullable
	INTO #TEMP_COLUMN_CHECK_4
	FROM sys.all_columns c
		JOIN sys.systypes t on c.system_type_id = t.xtype
		JOIN sys.all_objects o on c.object_id = o.object_id
	WHERE
		o.object_id = object_id('ErrorLog')
	ORDER BY c.column_id

	SELECT
		@COLUMN_NAME = [col_name], 
		@COLUMN_TYPE = [type_name], 
		@COLUMN_LENGTH = max_length, 
		@COLUMN_PRECISION = [precision], 
		@COLUMN_SCALE = [scale],
		@COLUMN_IS_IDENTITY = is_identity, 
		@COLUMN_IS_NULLABLE = is_nullable 
	FROM #TEMP_COLUMN_CHECK_4
	WHERE column_id = @LOOP_K

	WHILE (@@ROWCOUNT > 0)
		BEGIN
		
		IF (@COLUMN_NAME = 'ID')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 1 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ID in table ErrorLog is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Message')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'varchar' OR
				@COLUMN_LENGTH != 8000 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 1
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Message in table ErrorLog is invalid'
				
				GOTO Terminate_script 
			END			
		END
		ELSE IF (@COLUMN_NAME = 'AspNetUserId')
			BEGIN
			
			IF (
				(@COLUMN_TYPE = 'nvarchar' OR @COLUMN_TYPE = 'sysname') AND
				@COLUMN_LENGTH != 256 OR
				@COLUMN_PRECISION != 0 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column AspNetUserId in table ErrorLog is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'LogDate')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'datetime' OR
				@COLUMN_LENGTH != 8 OR
				@COLUMN_PRECISION != 23 OR
				@COLUMN_SCALE != 3 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column LogDate in table ErrorLog is invalid'
				
				GOTO Terminate_script
			END			
		END

		SET @LOOP_K = @LOOP_K +1

		SELECT
			@COLUMN_NAME = [col_name], 
			@COLUMN_TYPE = [type_name], 
			@COLUMN_LENGTH = max_length, 
			@COLUMN_PRECISION = [precision], 
			@COLUMN_SCALE = [scale], 
			@COLUMN_IS_IDENTITY = is_identity, 
			@COLUMN_IS_NULLABLE = is_nullable 
		FROM #TEMP_COLUMN_CHECK_4
		WHERE column_id = @LOOP_K
	END

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_4') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_4
	END
END
ELSE
	BEGIN
	
	PRINT 'Added New Table: dbo.ErrorLog'

	CREATE TABLE [dbo].[ErrorLog]
	(
		[ID] INT IDENTITY (1,1) PRIMARY KEY,
		[LogDate] DATETIME NOT NULL DEFAULT GETDATE(),
		[Message] VARCHAR(8000),
		[AspNetUserId] NVARCHAR(128) NOT NULL
	)

	GRANT DELETE, INSERT, REFERENCES, SELECT, UPDATE ON [dbo].[ErrorLog] TO PUBLIC
END

--=================================================================================--
--========================== BenfordsCurve TABLE ================================--
--=================================================================================--

IF OBJECT_ID('dbo.BenfordsCurve') IS NOT NULL
	BEGIN
	
	PRINT 'Table exists: dbo.BenfordsCurve'
	
	SELECT
		@COLUMN_VALID	= 1,
		@LOOP_K			= 1

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_5') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_5
	END

	SELECT 
		c.name as [col_name],
		c.column_id,
		t.name as [type_name],
		c.max_length,
		c.precision as [precision],
		c.scale as [scale],
		c.is_identity,
		c.is_nullable
	INTO #TEMP_COLUMN_CHECK_5
	FROM sys.all_columns c
		JOIN sys.systypes t on c.system_type_id = t.xtype
		JOIN sys.all_objects o on c.object_id = o.object_id
	WHERE
		o.object_id = object_id('BenfordsCurve')
	ORDER BY c.column_id

	SELECT
		@COLUMN_NAME = [col_name], 
		@COLUMN_TYPE = [type_name], 
		@COLUMN_LENGTH = max_length, 
		@COLUMN_PRECISION = [precision], 
		@COLUMN_SCALE = [scale],
		@COLUMN_IS_IDENTITY = is_identity, 
		@COLUMN_IS_NULLABLE = is_nullable 
	FROM #TEMP_COLUMN_CHECK_5
	WHERE column_id = @LOOP_K

	WHILE (@@ROWCOUNT > 0)
		BEGIN
		
		IF (@COLUMN_NAME = 'ID')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'int' OR 
				@COLUMN_LENGTH != 4 OR
				@COLUMN_PRECISION != 10 OR
				@COLUMN_SCALE != 0 OR
				@COLUMN_IS_IDENTITY != 1 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column ID in table BenfordsCurve is invalid'
				
				GOTO Terminate_script
			END			
		END
		ELSE IF (@COLUMN_NAME = 'Probability')
			BEGIN
			
			IF (
				@COLUMN_TYPE != 'decimal' OR
				@COLUMN_LENGTH != 5 OR
				@COLUMN_PRECISION != 3 OR
				@COLUMN_SCALE != 1 OR
				@COLUMN_IS_IDENTITY != 0 OR
				@COLUMN_IS_NULLABLE != 0
			)
				BEGIN
				
				PRINT '';				
				PRINT 'Error: Column Probability in table BenfordsCurve is invalid'
				
				GOTO Terminate_script
			END			
		END

		SET @LOOP_K = @LOOP_K +1

		SELECT
			@COLUMN_NAME = [col_name], 
			@COLUMN_TYPE = [type_name], 
			@COLUMN_LENGTH = max_length, 
			@COLUMN_PRECISION = [precision], 
			@COLUMN_SCALE = [scale], 
			@COLUMN_IS_IDENTITY = is_identity, 
			@COLUMN_IS_NULLABLE = is_nullable 
		FROM #TEMP_COLUMN_CHECK_5
		WHERE column_id = @LOOP_K
	END

	IF OBJECT_ID('tempdb..#TEMP_COLUMN_CHECK_5') IS NOT NULL
		BEGIN
		
		DROP TABLE #TEMP_COLUMN_CHECK_5
	END
END
ELSE
	BEGIN
	
	PRINT 'Added New Table: dbo.BenfordsCurve'
	
	CREATE TABLE [dbo].[BenfordsCurve]
	(
		[ID] INT IDENTITY (1,1) PRIMARY KEY,
		[Probability] DECIMAL(3,1) NOT NULL
	)

	GRANT DELETE, INSERT, REFERENCES, SELECT, UPDATE ON [dbo].[BenfordsCurve] TO PUBLIC

	REVOKE DELETE ON OBJECT::[dbo].[BenfordsCurve] FROM PUBLIC;
	REVOKE INSERT ON OBJECT::[dbo].[BenfordsCurve] FROM PUBLIC;
	REVOKE REFERENCES ON OBJECT::[dbo].[BenfordsCurve] FROM PUBLIC;
	REVOKE UPDATE ON OBJECT::[dbo].[BenfordsCurve] FROM PUBLIC;
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[BenfordsCurve])
BEGIN
	INSERT INTO [dbo].[BenfordsCurve] ([Probability])
	VALUES (30.1), (17.6), (12.5), (9.7), (7.9), (6.7), (5.8), (5.1), (4.6);
END;

--=================================================================================--

GOTO End_script

--=================================================================================--

Terminate_script:

	SET @MSG = '*************** WARNING ****************';

	RAISERROR(@MSG, 1, 15) WITH NOWAIT

	SET @MSG = 'Script terminated. Review error messages.';

	RAISERROR(@MSG, 1, 15) WITH NOWAIT
	
	GOTO End_script

--=================================================================================--
	
End_script:

--=================================================================================--

SELECT * FROM [dbo].[BenfordsCurve]