/*
  Adds egg-count tracking to existing dbo.sales table without breaking existing money-based fields.

  - EggSalesCount: total eggs sold (e.g., trays*30 + pieces)
*/

IF COL_LENGTH('dbo.sales', 'EggSalesCount') IS NULL
BEGIN
    ALTER TABLE dbo.sales
    ADD EggSalesCount INT NOT NULL CONSTRAINT DF_sales_EggSalesCount DEFAULT (0);
END;

