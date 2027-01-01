using EggPalAPI.Models.Payload;
using EggPalAPI.Models;
using Microsoft.EntityFrameworkCore;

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
                    EggSize = payload.EggSize,
                    EggSalesCount = payload.EggSalesCount
                };
                _context.Sales.Add(log);
                _context.SaveChanges();
            }
            catch(Exception)
            {
                throw;
            }
        }

        public void LogEggLoss(string eggSize, string reason, int quantity)
        {
            _context.Egglosses.Add(new Eggloss
            {
                EggSize = eggSize,
                Reason = reason,
                Quantity = quantity,
                LogDate = DateOnly.FromDateTime(DateTime.Now)
            });
            _context.SaveChanges();
        }

        public (List<Eggharvest> Items, int TotalCount) GetHarvestHistory(int page, int pageSize, string? search)
        {
            var query = _context.Eggharvests.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                if (DateOnly.TryParse(search, out var parsedDate))
                {
                    query = query.Where(h => h.HarvestDate == parsedDate);
                }
            }

            query = query.OrderByDescending(h => h.HarvestDate).ThenByDescending(h => h.Id);

            var total = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return (items, total);
        }

        public (List<Sale> Items, int TotalCount) GetSalesHistory(int page, int pageSize, string? search)
        {
            var query = _context.Sales.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.EggSize.Contains(search));
            }

            query = query.OrderByDescending(s => s.LogData).ThenByDescending(s => s.Id);

            var total = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return (items, total);
        }

        public (List<Eggloss> Items, int TotalCount) GetEggLossHistory(int page, int pageSize, string? search)
        {
            var query = _context.Egglosses.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(l => l.EggSize.Contains(search) || l.Reason.Contains(search));
            }

            query = query.OrderByDescending(l => l.LogDate).ThenByDescending(l => l.Id);

            var total = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return (items, total);
        }

        public (List<Expense> Items, int TotalCount) GetExpensesHistory(int page, int pageSize, string? search)
        {
            var query = _context.Expenses.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Category.Contains(search));
            }

            query = query.OrderByDescending(e => e.LogDate).ThenByDescending(e => e.Id);

            var total = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return (items, total);
        }
    }
}
