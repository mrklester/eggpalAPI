/*
  SeedDemoData.sql

  Fills EggPal with about 12 months of made-up farm data (ending today) so every
  dashboard and analytics page has something to show.

  - Your own records are never changed or deleted.
  - Every demo row is remembered in dbo.demodata, so RemoveDemoData.sql can
    delete exactly those rows later.
  - Running it twice does nothing the second time. To refresh the data, run
    RemoveDemoData.sql first.

  While demo data is loaded, totals include BOTH your records and the demo rows.

  Needs: CreateEggLossTable.sql and AddEggSalesCountToSales.sql to be run first.
  Run manually in SSMS.
*/

USE eggpal;
GO

IF OBJECT_ID('dbo.demodata', 'U') IS NULL
    CREATE TABLE dbo.demodata
    (
        TableName VARCHAR(50) NOT NULL,
        RowId INT NOT NULL,
        PRIMARY KEY (TableName, RowId)
    );
GO

SET NOCOUNT ON;
SET XACT_ABORT ON; -- any error undoes everything

IF EXISTS (SELECT 1 FROM dbo.demodata)
BEGIN
    PRINT 'Demo data is already loaded. Nothing was added. Run RemoveDemoData.sql first to refresh it.';
    RETURN;
END;

IF OBJECT_ID('dbo.eggloss', 'U') IS NULL
    THROW 50000, 'Table dbo.eggloss is missing. Run CreateEggLossTable.sql first.', 1;

DECLARE @today DATE = CAST(GETDATE() AS DATE);
DECLARE @thisMonth DATE = DATEFROMPARTS(YEAR(@today), MONTH(@today), 1);
DECLARE @start DATE = DATEADD(MONTH, -11, @thisMonth);

BEGIN TRANSACTION;

-- One row per day. MonthNo is 0 for the oldest month and 11 for this month.
SELECT
    [Day] = d.[Day],
    MonthNo = DATEDIFF(MONTH, @start, d.[Day])
INTO #days
FROM
(
    SELECT TOP (DATEDIFF(DAY, @start, @today) + 1)
        [Day] = DATEADD(DAY, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1, @start)
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
) d;

/*
  Eggs per day and size. Each size has its own story, so the trend page is interesting:
    small  = slowly going down       medium = steady
    large  = going up                xlarge = going up, then a drop this month
  Each day also varies by up to 12% up or down. The same day always gets the same number.
*/
SELECT
    d.[Day],
    s.Size,
    Eggs = CAST(ROUND(s.Base * (0.88 + (ABS(CAST(CAST(HASHBYTES('MD5', CONCAT(CONVERT(CHAR(8), d.[Day], 112), s.Size)) AS BINARY(4)) AS BIGINT)) % 25) / 100.0), 0) AS INT)
INTO #eggs
FROM #days d
CROSS APPLY (VALUES
    ('small',  32.0 - 1.2 * d.MonthNo),
    ('medium', 38.0),
    ('large',  28.0 + 1.6 * d.MonthNo),
    ('xlarge', CASE WHEN d.MonthNo = 11 THEN 13.0 ELSE 10.0 + 0.8 * d.MonthNo END)
) s(Size, Base);

-- Harvests
INSERT INTO dbo.eggharvest (HarvestDate, Small, Medium, Large, [XLarge], TotalQuantity)
OUTPUT 'eggharvest', inserted.Id INTO dbo.demodata (TableName, RowId)
SELECT
    [Day],
    SUM(CASE WHEN Size = 'small'  THEN Eggs ELSE 0 END),
    SUM(CASE WHEN Size = 'medium' THEN Eggs ELSE 0 END),
    SUM(CASE WHEN Size = 'large'  THEN Eggs ELSE 0 END),
    SUM(CASE WHEN Size = 'xlarge' THEN Eggs ELSE 0 END),
    SUM(Eggs)
FROM #eggs
GROUP BY [Day]
ORDER BY [Day];

-- Broken, eaten or given-away eggs: a few every 5 days
SELECT
    d.[Day],
    x.Size,
    x.Reason,
    x.Quantity
INTO #losses
FROM (SELECT [Day], N = DATEDIFF(DAY, @start, [Day]) FROM #days) d
CROSS APPLY (VALUES
    (CHOOSE(d.N / 5 % 4 + 1, 'small', 'large', 'medium', 'xlarge'),
     CHOOSE(d.N / 5 % 3 + 1, 'broken', 'eaten', 'given away'),
     2 + d.N / 5 % 5)
) x(Size, Reason, Quantity)
WHERE d.N % 5 = 4;

INSERT INTO dbo.eggloss (EggSize, Reason, Quantity, LogDate)
OUTPUT 'eggloss', inserted.Id INTO dbo.demodata (TableName, RowId)
SELECT Size, Reason, Quantity, [Day]
FROM #losses
ORDER BY [Day];

/*
  Sales: once a week per size, the last one 3 days ago. Each time, all full trays
  (30 eggs) in stock are sold, so sales never exceed the eggs available.
*/
;WITH saleDays AS
(
    SELECT [Day] FROM #days WHERE DATEDIFF(DAY, [Day], @today) % 7 = 3
),
stock AS
(
    SELECT
        s.[Day],
        z.Size,
        z.Price,
        SoldSoFar =
        (
            (SELECT SUM(e.Eggs) FROM #eggs e WHERE e.Size = z.Size AND e.[Day] <= s.[Day])
            - ISNULL((SELECT SUM(l.Quantity) FROM #losses l WHERE l.Size = z.Size AND l.[Day] <= s.[Day]), 0)
        ) / 30 * 30
    FROM saleDays s
    CROSS JOIN (VALUES ('small', 6), ('medium', 7), ('large', 8), ('xlarge', 9)) z(Size, Price)
),
sold AS
(
    SELECT *, Eggs = SoldSoFar - LAG(SoldSoFar, 1, 0) OVER (PARTITION BY Size ORDER BY [Day])
    FROM stock
)
INSERT INTO dbo.sales (EggSize, Amount, EggSalesCount, LogData)
OUTPUT 'sales', inserted.ID INTO dbo.demodata (TableName, RowId)
SELECT Size, Eggs * Price, Eggs, [Day]
FROM sold
WHERE Eggs > 0
ORDER BY [Day];

/*
  Expenses: feed on the 1st and 15th, transportation every Saturday.
  Three months ago the feed cost doubles, so one month shows a loss.
*/
INSERT INTO dbo.expenses (Category, Amount, LogDate)
OUTPUT 'expenses', inserted.Id INTO dbo.demodata (TableName, RowId)
SELECT 'feeds', CASE WHEN MonthNo = 8 THEN 14000 ELSE 6500 + 100 * MonthNo END, [Day]
FROM #days
WHERE DAY([Day]) IN (1, 15)
UNION ALL
SELECT 'transportation', 350, [Day]
FROM #days
WHERE DATEDIFF(DAY, '19000106', [Day]) % 7 = 0; -- 1900-01-06 was a Saturday

COMMIT TRANSACTION;

DROP TABLE #days, #eggs, #losses;

SELECT TableName, RowsAdded = COUNT(*) FROM dbo.demodata GROUP BY TableName ORDER BY TableName;
PRINT 'Demo data added. Run RemoveDemoData.sql to take it out again.';
