/*
  Creates dbo.flock: the date the chickens arrived. Used to work out how many
  days it took to get the first egg. The app keeps one row in this table.

  Safe to run more than once. Run manually in SSMS against the eggpal database.
*/

IF OBJECT_ID('dbo.flock', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.flock
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ArrivalDate DATE NOT NULL
    );
END;
