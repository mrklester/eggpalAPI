/*
  Stored procedure used by EggPalAPI to retrieve egg inventory totals.

  Returns:
    - TotalEggsHarvested: SUM(eggharvest.TotalQuantity)
    - TotalEggsSold:      SUM(sales.EggSalesCount)
    - EggsLeft:           TotalEggsHarvested - TotalEggsSold

  Test in SSMS after running this script:
    EXEC dbo.GetEggInventoryLeft;
*/

CREATE OR ALTER PROCEDURE dbo.GetEggInventoryLeft
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH totals AS
    (
        SELECT
            TotalEggsHarvested = ISNULL((SELECT SUM(TotalQuantity) FROM eggharvest), 0),
            TotalEggsSold      = ISNULL((SELECT SUM(EggSalesCount) FROM sales), 0)
    )
    SELECT
        TotalEggsHarvested,
        TotalEggsSold,
        EggsLeft = TotalEggsHarvested - TotalEggsSold
    FROM totals;
END;

