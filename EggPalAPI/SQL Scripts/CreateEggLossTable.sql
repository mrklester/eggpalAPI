/*
  Creates dbo.eggloss: eggs that left the farm's stock without being sold
  (broken, eaten or given away). Used to work out how many eggs are left.

  Safe to run more than once. Run manually in SSMS against the eggpal database.
*/

IF OBJECT_ID('dbo.eggloss', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.eggloss
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        EggSize VARCHAR(100) NOT NULL,
        Reason VARCHAR(100) NOT NULL,
        Quantity INT NOT NULL CONSTRAINT CK_eggloss_Quantity CHECK (Quantity > 0),
        LogDate DATE NOT NULL CONSTRAINT DF_eggloss_LogDate DEFAULT (GETDATE())
    );
END;
