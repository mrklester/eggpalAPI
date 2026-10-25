using EggPalAPI.Repository;

namespace EggPalAPI.Services
{
    public class DashboardService
    {
        private readonly DashboardRepository _dashboardRepository;
        public DashboardService(DashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public int GetExpenses()
        {
            return _dashboardRepository.GetExpenses();
        }

        public int GetProfit()
        {
            return _dashboardRepository.GetProfit();
        }

        public int GetSales()
        {
            return _dashboardRepository.GetSales();
        }
    }
}
