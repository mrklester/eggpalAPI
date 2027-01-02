/*
  DeleteDataByYear.sql

  Deletes every harvest, sale, expense and egg loss record from one year.
  This includes your own records, not only demo data.

  How to use:
    1. Set @year below.
    2. Run it with @delete = 0. It only shows how many records would be deleted.
    3. BACK UP THE DATABASE. Deleted records can't be brought back without a backup.
    4. Set @delete = 1 and run it again to delete them.

  Not deleted: the chickens' arrival date (dbo.flock) and the egg sizes.
  To remove only demo data, use RemoveDemoData.sql instead.

  Run manually in SSMS.
*/

USE eggpal;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON; -- any error undoes everything

DECLARE @year INT = 2026;
DECLARE @delete BIT = 0; -- 0 = only show the counts, 1 = delete

DECLARE @start DATE = DATEFROMPARTS(@year, 1, 1);
DECLARE @end DATE = DATEADD(YEAR, 1, @start); -- not included

SELECT [Year] = @year, [Table] = 'eggharvest', Records = COUNT(*) FROM dbo.eggharvest WHERE HarvestDate >= @start AND HarvestDate < @end
UNION ALL
SELECT @year, 'sales', COUNT(*) FROM dbo.sales WHERE LogData >= @start AND LogData < @end
UNION ALL
SELECT @year, 'expenses', COUNT(*) FROM dbo.expenses WHERE LogDate >= @start AND LogDate < @end
UNION ALL
SELECT @year, 'eggloss', COUNT(*) FROM dbo.eggloss WHERE LogDate >= @start AND LogDate < @end;

IF @delete = 0
BEGIN
    PRINT 'Preview only. Nothing was deleted. Set @delete = 1 to delete these records.';
    RETURN;
END;

BEGIN TRANSACTION;

DELETE FROM dbo.eggharvest WHERE HarvestDate >= @start AND HarvestDate < @end;
DELETE FROM dbo.sales      WHERE LogData     >= @start AND LogData     < @end;
DELETE FROM dbo.expenses   WHERE LogDate     >= @start AND LogDate     < @end;
DELETE FROM dbo.eggloss    WHERE LogDate     >= @start AND LogDate     < @end;

COMMIT TRANSACTION;

PRINT CONCAT('Done. All records from ', @year, ' were deleted.');
