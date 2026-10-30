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

        public int GetProfit()
        {
            var totalSales = _context.Sales.Sum(s => s.Amount);
            var totalExpenses = _context.Expenses.Sum(e => e.Amount);
            return totalSales - totalExpenses;
        }

        public int GetSales()
        {
            return _context.Sales.Sum(s => s.Amount);
        }

        public int GetExpenses()
        {
            return _context.Expenses.Sum(e => e.Amount);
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
