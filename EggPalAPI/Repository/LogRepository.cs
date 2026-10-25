using EggPalAPI.Models.Payload;
using EggPalAPI.Models;

namespace EggPalAPI.Repository
{
    public class LogRepository
    {

		private readonly EggpalContext _context;
        public LogRepository(EggpalContext context)
        {
            _context = context;
        }

        public void LogEggHarvest(LogHarvest payload)
        {
			try
            {
                var log = new Eggharvest
                {
                    Small = payload.Small,
                    Medium = payload.Medium,
                    Large = payload.Large,
                    Xlarge = payload.XLarge,
                    TotalQuantity = payload.Small + payload.Medium + payload.Large + payload.XLarge,
                    HarvestDate = DateOnly.FromDateTime(DateTime.UtcNow)
                };
                _context.Eggharvests.Add(log);
                _context.SaveChanges();
            }
			catch (Exception)
			{
				throw;
			}
        }

        public void LogExpenses(LogExpensesPayload payload)
        {
            try
            {
                var log = new Expense
                {
                    Amount = payload.Amount,
                    Category = payload.Category,
                    LogDate = DateOnly.FromDateTime(DateTime.UtcNow)
                };
                _context.Expenses.Add(log);
                _context.SaveChanges();
            }
            catch(Exception)
            {
                throw;
            }
        }

        public void LogSales(LogSalesPayload payload)
        {
            try
            {
                var log = new Sale
                {
                    Amount = payload.Amount,
                    EggSize = payload.EggSize
                };
                _context.Sales.Add(log);
                _context.SaveChanges();
            }
            catch(Exception)
            {
                throw;
            }
        }
    }
}
