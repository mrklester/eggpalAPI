using EggPalAPI.Repository;
using EggPalAPI.Models.Response;

namespace EggPalAPI.Services
{
    public class DashboardService
    {
        private readonly DashboardRepository _dashboardRepository;
        public DashboardService(DashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public int GetExpenses(int year, int month)
        {
            return _dashboardRepository.GetExpensesForMonth(year, month);
        }

        public int GetSales(int year, int month)
        {
            return _dashboardRepository.GetSalesForMonth(year, month);
        }

        public int GetProfit(int year, int month)
        {
            var sales = _dashboardRepository.GetSalesForMonth(year, month);
            var expenses = _dashboardRepository.GetExpensesForMonth(year, month);
            return sales - expenses;
        }

        public EggProductionMonthResponse GetEggProductionMonth(int year, int month)
        {
            var rows = _dashboardRepository.GetEggProductionByMonth(year, month);

            var response = new EggProductionMonthResponse
            {
                Month = month,
                Days = rows.Select(r => new EggProductionDayResponse
                {
                    Date = r.HarvestDate.ToString("yyyy-MM-dd"),
                    Totals = new EggProductionTotalsResponse
                    {
                        Small = r.Small,
                        Medium = r.Medium,
                        Large = r.Large,
                        Xlarge = r.Xlarge
                    }
                }).ToList()
            };

            return response;
        }

        public List<EggProductionStatsResponse> GetEggProductionStatsBySize(int year, int month)
        {
            var rows = _dashboardRepository.GetEggProductionStatsBySize(year, month);

            return rows.Select(r => new EggProductionStatsResponse
            {
                Size = r.Size,
                Peak = r.Peak,
                Average = r.Average,
                Lowest = r.Lowest
            }).ToList();
        }
    }
}
