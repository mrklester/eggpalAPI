/*
  BackfillMissingEggHarvestDays.sql

  Purpose:
    Ensures there is at least one harvest record for every calendar day from the
    earliest existing record in dbo.eggharvest through today.

  Behavior:
    - Uses MIN(HarvestDate) from dbo.eggharvest as the starting date.
    - Loops day-by-day up to today's date (server local time via GETDATE()).
    - If a row already exists for a date, it is left unchanged.
    - If no row exists for a date, inserts a new row with 0 quantities.
    - Does NOT create duplicates for dates that already have entries.
    - Does NOT modify or delete any existing rows.

  Notes:
    - If dbo.eggharvest is empty, the script prints a message and exits (because
      there is no "earliest existing record" to anchor the date range).
    - If duplicate dates already exist, the script will not fix them; it will
      print a warning so you can address them separately.

  Run manually in SSMS against the correct database (e.g., eggpal).
*/

SET NOCOUNT ON;

DECLARE @startDate DATE = (SELECT MIN(HarvestDate) FROM dbo.eggharvest);
DECLARE @today     DATE = CAST(GETDATE() AS DATE);

IF @startDate IS NULL
BEGIN
    PRINT 'dbo.eggharvest has no rows. No earliest HarvestDate exists; nothing to backfill.';
    RETURN;
END;

IF EXISTS
(
    SELECT 1
    FROM dbo.eggharvest
    GROUP BY HarvestDate
    HAVING COUNT(*) > 1
)
BEGIN
    PRINT 'WARNING: Duplicate HarvestDate values already exist in dbo.eggharvest. This script will not modify or remove duplicates.';
END;

DECLARE @d DATE = @startDate;

WHILE @d <= @today
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.eggharvest WHERE HarvestDate = @d)
    BEGIN
        INSERT INTO dbo.eggharvest
        (
            HarvestDate,
            Small,
            Medium,
            Large,
            [XLarge],
            TotalQuantity
        )
        VALUES
        (
            @d,
            0,
            0,
            0,
            0,
            0
        );
    END;

    SET @d = DATEADD(DAY, 1, @d);
END;

PRINT 'Backfill complete.';

