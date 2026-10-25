using EggPalAPI.Models;

namespace EggPalAPI.Repository
{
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
    }
}
