USE [wmac_widgets];
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

DELETE FROM [dbo].[TimeTracker];
DELETE FROM [dbo].[Contacts];
DELETE FROM [dbo].[Projects];
DELETE FROM [dbo].[Clients];
DELETE FROM [dbo].[ErrorLog];
DELETE FROM [dbo].[BenfordsCurve];

DBCC CHECKIDENT (N'dbo.TimeTracker', RESEED, 0);
DBCC CHECKIDENT (N'dbo.Contacts', RESEED, 0);
DBCC CHECKIDENT (N'dbo.Projects', RESEED, 0);
DBCC CHECKIDENT (N'dbo.Clients', RESEED, 0);
DBCC CHECKIDENT (N'dbo.ErrorLog', RESEED, 0);
DBCC CHECKIDENT (N'dbo.BenfordsCurve', RESEED, 0);

COMMIT TRANSACTION;
PRINT 'Cleared all rows from the wmac_widgets application tables and reset the identity seed values to 0.';