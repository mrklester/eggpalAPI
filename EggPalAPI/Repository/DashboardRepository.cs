using EggPalAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EggPalAPI.Repository
{
    public class EggProductionDayTotalsRow
    {
        public DateOnly HarvestDate { get; set; }
        public int Small { get; set; }
        public int Medium { get; set; }
        public int Large { get; set; }
        public int Xlarge { get; set; }
    }

    public class EggProductionStatRow
    {
        public string Size { get; set; } = string.Empty;
        public int Peak { get; set; }
        public decimal Average { get; set; }
        public int Lowest { get; set; }
    }

    public class DashboardRepository
    {
        private readonly EggpalContext _context;

        public DashboardRepository(EggpalContext context)
        {
            _context = context;
        }

        public int GetSalesForMonth(int year, int month)
        {
            var start = new DateOnly(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            return _context.Sales
                .AsNoTracking()
                .Where(s => s.LogData >= start && s.LogData <= end)
                .Sum(s => (int?)s.Amount) ?? 0;
        }

        public int GetExpensesForMonth(int year, int month)
        {
            var start = new DateOnly(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            return _context.Expenses
                .AsNoTracking()
                .Where(e => e.LogDate >= start && e.LogDate <= end)
                .Sum(e => (int?)e.Amount) ?? 0;
        }

        public List<EggProductionDayTotalsRow> GetEggProductionByMonth(int year, int month)
        {
            var sqlPath = Path.Combine(AppContext.BaseDirectory, "StoredProcedure", "ExecGetEggProductionByMonth.sql");
            var sql = File.ReadAllText(sqlPath);

            var yearParam = new SqlParameter("@year", year);
            var monthParam = new SqlParameter("@month", month);

            return _context.Database.SqlQueryRaw<EggProductionDayTotalsRow>(sql, yearParam, monthParam).ToList();
        }

        public List<EggProductionStatRow> GetEggProductionStatsBySize(int year, int month)
        {
            var sqlPath = Path.Combine(AppContext.BaseDirectory, "StoredProcedure", "ExecGetEggProductionStatsBySize.sql");
            var sql = File.ReadAllText(sqlPath);

            var yearParam = new SqlParameter("@year", year);
            var monthParam = new SqlParameter("@month", month);

            return _context.Database.SqlQueryRaw<EggProductionStatRow>(sql, yearParam, monthParam).ToList();
        }
    }
}
