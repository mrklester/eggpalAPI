using EggPalAPI.Models;
using EggPalAPI.Models.Response;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace EggPalAPI.Repository
{
    public class EggProductionSizeMetricsRow
    {
        public string Size { get; set; } = string.Empty;
        public int Peak { get; set; }
        public decimal Average { get; set; }
        public int Lowest { get; set; }
        public int Total { get; set; }
    }

    public class AnalyticsRepository
    {
        private readonly EggpalContext _context;

        public AnalyticsRepository(EggpalContext context)
        {
            _context = context;
        }

        public (int Sales, int Expenses) GetSalesAndExpensesTotalsForMonth(int year, int month)
        {
            var start = new DateOnly(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var sales = _context.Sales
                .AsNoTracking()
                .Where(s => s.LogData >= start && s.LogData <= end)
                .Sum(s => (int?)s.Amount) ?? 0;

            var expenses = _context.Expenses
                .AsNoTracking()
                .Where(e => e.LogDate >= start && e.LogDate <= end)
                .Sum(e => (int?)e.Amount) ?? 0;

            return (sales, expenses);
        }

        public List<EggProductionSizeMetricsRow> GetEggProductionMetricsBySizeForMonth(int year, int month)
        {
            var sqlPath = Path.Combine(AppContext.BaseDirectory, "StoredProcedure", "ExecGetEggProductionMetricsBySize.sql");
            var sql = File.ReadAllText(sqlPath);

            var yearParam = new SqlParameter("@year", year);
            var monthParam = new SqlParameter("@month", month);

            return _context.Database.SqlQueryRaw<EggProductionSizeMetricsRow>(sql, yearParam, monthParam).ToList();
        }

        public class EggInventoryLeftRow
        {
            public int TotalEggsHarvested { get; set; }
            public int TotalEggsSold { get; set; }
            public int EggsLeft { get; set; }
        }

        public EggInventoryLeftRow GetEggInventoryLeft()
        {
            var sqlPath = Path.Combine(AppContext.BaseDirectory, "StoredProcedure", "ExecGetEggInventoryLeft.sql");
            var sql = File.ReadAllText(sqlPath);

            // Proc returns exactly one row; default to zeros if something unexpected happens.
            return _context.Database.SqlQueryRaw<EggInventoryLeftRow>(sql).AsEnumerable().FirstOrDefault()
                ?? new EggInventoryLeftRow { TotalEggsHarvested = 0, TotalEggsSold = 0, EggsLeft = 0 };
        }

        public Dictionary<string, int> GetEggsHarvestedBySize()
        {
            var row = _context.Eggharvests
                .AsNoTracking()
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Small = g.Sum(h => h.Small),
                    Medium = g.Sum(h => h.Medium),
                    Large = g.Sum(h => h.Large),
                    Xlarge = g.Sum(h => h.Xlarge)
                })
                .FirstOrDefault();

            return new Dictionary<string, int>
            {
                ["small"] = row?.Small ?? 0,
                ["medium"] = row?.Medium ?? 0,
                ["large"] = row?.Large ?? 0,
                ["xlarge"] = row?.Xlarge ?? 0
            };
        }

        public Dictionary<string, int> GetEggsSoldBySize() =>
            _context.Sales
                .AsNoTracking()
                .GroupBy(s => s.EggSize.Trim().ToLower())
                .Select(g => new { Size = g.Key, Count = g.Sum(s => s.EggSalesCount) })
                .ToDictionary(x => x.Size, x => x.Count);

        public Dictionary<string, int> GetEggsLostBySize() =>
            _context.Egglosses
                .AsNoTracking()
                .GroupBy(l => l.EggSize)
                .Select(g => new { Size = g.Key, Count = g.Sum(l => l.Quantity) })
                .ToDictionary(x => x.Size, x => x.Count);

        public int CountSalesWithoutEggCount() => _context.Sales.Count(s => s.EggSalesCount == 0);

        public List<AnalyticsEggProductionTrendMonthResponse> GetEggProductionByMonth(DateOnly start, DateOnly endExclusive)
        {
            return _context.Eggharvests
                .AsNoTracking()
                .Where(h => h.HarvestDate >= start && h.HarvestDate < endExclusive)
                .GroupBy(h => new { h.HarvestDate.Year, h.HarvestDate.Month })
                .Select(g => new AnalyticsEggProductionTrendMonthResponse
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    DaysLogged = g.Select(h => h.HarvestDate).Distinct().Count(),
                    Small = g.Sum(h => h.Small),
                    Medium = g.Sum(h => h.Medium),
                    Large = g.Sum(h => h.Large),
                    Xlarge = g.Sum(h => h.Xlarge)
                })
                .ToList();
        }

        public int GetFeedExpenses(DateOnly start, DateOnly endExclusive) =>
            _context.Expenses
                .AsNoTracking()
                .Where(e => e.Category == "feeds" && e.LogDate >= start && e.LogDate < endExclusive)
                .Sum(e => (int?)e.Amount) ?? 0;

        /// <summary>Only sales that have an egg count, so amount / count is a real price per egg.</summary>
        public (int Amount, int Eggs) GetCountedSales(DateOnly start, DateOnly endExclusive)
        {
            var sales = _context.Sales
                .AsNoTracking()
                .Where(s => s.EggSalesCount > 0 && s.LogData >= start && s.LogData < endExclusive);

            return (sales.Sum(s => (int?)s.Amount) ?? 0, sales.Sum(s => (int?)s.EggSalesCount) ?? 0);
        }
    }
}

