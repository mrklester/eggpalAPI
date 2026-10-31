using EggPalAPI.Models.Payload;
using EggPalAPI.Repository;
using EggPalAPI.Models.Response;

namespace EggPalAPI.Services
{
    public class LogService
    {
        private readonly LogRepository _logRepository;

        public LogService(LogRepository logRepository)
        {
            _logRepository = logRepository;
        }
        public void LogEggHarvest(LogHarvest payload)
        {
            _logRepository.LogEggHarvest(payload);
        }

        public void LogExpenses(LogExpensesPayload payload)
        {
            _logRepository.LogExpenses(payload);
        }

        public void LogSales(LogSalesPayload payload)
        {
            _logRepository.LogSales(payload);
        }

        public PagedResponse<HarvestHistoryItemResponse> GetHarvestHistory(int page, int pageSize, string? search)
        {
            var (items, total) = _logRepository.GetHarvestHistory(page, pageSize, search);

            return new PagedResponse<HarvestHistoryItemResponse>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = total,
                Items = items.Select(h => new HarvestHistoryItemResponse
                {
                    Id = h.Id,
                    Date = h.HarvestDate.ToString("yyyy-MM-dd"),
                    Small = h.Small,
                    Medium = h.Medium,
                    Large = h.Large,
                    Xlarge = h.Xlarge,
                    TotalQuantity = h.TotalQuantity
                }).ToList()
            };
        }

        public PagedResponse<SalesHistoryItemResponse> GetSalesHistory(int page, int pageSize, string? search)
        {
            var (items, total) = _logRepository.GetSalesHistory(page, pageSize, search);

            return new PagedResponse<SalesHistoryItemResponse>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = total,
                Items = items.Select(s => new SalesHistoryItemResponse
                {
                    Id = s.Id,
                    Date = s.LogData.ToString("yyyy-MM-dd"),
                    EggSize = s.EggSize,
                    Amount = s.Amount
                }).ToList()
            };
        }

        public PagedResponse<ExpensesHistoryItemResponse> GetExpensesHistory(int page, int pageSize, string? search)
        {
            var (items, total) = _logRepository.GetExpensesHistory(page, pageSize, search);

            return new PagedResponse<ExpensesHistoryItemResponse>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = total,
                Items = items.Select(e => new ExpensesHistoryItemResponse
                {
                    Id = e.Id,
                    Date = e.LogDate.ToString("yyyy-MM-dd"),
                    Category = e.Category,
                    Amount = e.Amount
                }).ToList()
            };
        }
    }
}