/*
  Stored procedure used by EggPalAPI to retrieve daily egg production totals by size
  for a given year/month.

  Test in SSMS after running this script:
    EXEC dbo.GetEggProductionByMonth @year = 2026, @month = 10;
*/

CREATE OR ALTER PROCEDURE dbo.GetEggProductionByMonth
    @year  INT,
    @month INT
AS
BEGIN
    SET NOCOUNT ON;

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
    ORDER BY CAST(HarvestDate AS date);
END;

