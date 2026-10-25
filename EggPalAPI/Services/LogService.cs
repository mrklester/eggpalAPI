using EggPalAPI.Models.Payload;
using EggPalAPI.Repository;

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
    }
}