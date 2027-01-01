/*
  RemoveDemoData.sql

  Deletes only the rows added by SeedDemoData.sql, using the list in dbo.demodata.
  Your own records are kept. Safe to run more than once. Run manually in SSMS.
*/

USE eggpal;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON; -- any error undoes everything

IF OBJECT_ID('dbo.demodata', 'U') IS NULL
BEGIN
    PRINT 'No demo data found. Nothing was removed.';
    RETURN;
END;

BEGIN TRANSACTION;

DELETE t FROM dbo.eggharvest t JOIN dbo.demodata d ON d.TableName = 'eggharvest' AND d.RowId = t.Id;
DELETE t FROM dbo.eggloss    t JOIN dbo.demodata d ON d.TableName = 'eggloss'    AND d.RowId = t.Id;
DELETE t FROM dbo.sales      t JOIN dbo.demodata d ON d.TableName = 'sales'      AND d.RowId = t.ID;
DELETE t FROM dbo.expenses   t JOIN dbo.demodata d ON d.TableName = 'expenses'   AND d.RowId = t.Id;

DROP TABLE dbo.demodata;

COMMIT TRANSACTION;

PRINT 'Demo data removed. Your own records were kept.';
