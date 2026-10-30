/*
  Stored procedure used by EggPalAPI to retrieve egg production stats per size
  for a given year/month.

  Returns one row per size with:
    size (lowercase) + peak + average + lowest

  Test in SSMS after running this script:
    EXEC dbo.GetEggProductionStatsBySize @year = 2026, @month = 10;
*/

CREATE OR ALTER PROCEDURE dbo.GetEggProductionStatsBySize
    @year  INT,
    @month INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH daily AS (
        SELECT
            CAST(HarvestDate AS date) AS HarvestDate,
            SUM(Small) AS Small,
            SUM(Medium) AS Medium,
            SUM(Large) AS Large,
            SUM([XLarge]) AS Xlarge
        FROM eggharvest
        WHERE YEAR(HarvestDate) = @year
          AND MONTH(HarvestDate) = @month
        GROUP BY CAST(HarvestDate AS date)
    ),
    unpvt AS (
        SELECT
            size = v.Size,
            value = v.Value
        FROM daily
        CROSS APPLY (VALUES
            ('small',  Small),
            ('medium', Medium),
            ('large',  Large),
            ('xlarge', Xlarge)
        ) v(Size, Value)
    )
    SELECT
        size,
        peak = MAX(value),
        average = CAST(AVG(CAST(value AS decimal(18,2))) AS decimal(18,2)),
        lowest = MIN(value)
    FROM unpvt
    GROUP BY size
    ORDER BY size;
END;

