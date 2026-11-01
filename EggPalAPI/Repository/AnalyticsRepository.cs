using EggPalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EggPalAPI.Repository
{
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
    }
}

