using EggPalAPI.Models;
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
    }
}

