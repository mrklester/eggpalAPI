/*
  Executed by EggPalAPI repository code (ADO/EF).

  NOTE: This is intentionally just the EXEC statement (no GO batches).
  The stored procedure itself is created by running:
    StoredProcedure/GetEggProductionByMonth.sql
*/

EXEC dbo.GetEggProductionByMonth @year, @month;

