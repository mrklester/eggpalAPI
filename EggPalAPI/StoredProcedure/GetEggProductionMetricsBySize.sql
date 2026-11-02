/*
  Stored procedure to retrieve egg production metrics per size for a given year/month.

  Returns one row per size with:
    Size (lowercase) + Peak + Average + Lowest + Total

  Test in SSMS after running this script:
    EXEC dbo.GetEggProductionMetricsBySize @year = 2026, @month = 10;
*/

CREATE OR ALTER PROCEDURE dbo.GetEggProductionMetricsBySize
    @year  INT,
    @month INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH daily AS (
        SELECT
            CAST(HarvestDate AS date) AS HarvestDate,
            SUM(Small)     AS Small,
            SUM(Medium)    AS Medium,
            SUM(Large)     AS Large,
            SUM([XLarge])  AS Xlarge
        FROM eggharvest
        WHERE YEAR(HarvestDate) = @year
          AND MONTH(HarvestDate) = @month
        GROUP BY CAST(HarvestDate AS date)
    ),
    unpvt AS (
        SELECT
            size  = v.Size,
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
        Size    = size,
        Peak    = MAX(value),
        Average = CAST(AVG(CAST(value AS decimal(18,2))) AS decimal(18,2)),
        Lowest  = MIN(value),
        Total   = SUM(value)
    FROM unpvt
    GROUP BY size
    ORDER BY size;
END;

