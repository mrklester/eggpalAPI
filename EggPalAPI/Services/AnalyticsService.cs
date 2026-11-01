using EggPalAPI.Models.Response;
using EggPalAPI.Repository;

namespace EggPalAPI.Services
{
    public class AnalyticsService
    {
        private readonly AnalyticsRepository _analyticsRepository;

        public AnalyticsService(AnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        public AnalyticsProfitComparisonResponse GetProfitComparison(int fromYear, int fromMonth, int toYear, int toMonth)
        {
            var (fromSales, fromExpenses) = _analyticsRepository.GetSalesAndExpensesTotalsForMonth(fromYear, fromMonth);
            var (toSales, toExpenses) = _analyticsRepository.GetSalesAndExpensesTotalsForMonth(toYear, toMonth);

            var fromProfit = fromSales - fromExpenses;
            var toProfit = toSales - toExpenses;

            return new AnalyticsProfitComparisonResponse
            {
                From = new AnalyticsMonthTotalsResponse
                {
                    Year = fromYear,
                    Month = fromMonth,
                    Totals = new AnalyticsTotalsResponse
                    {
                        Sales = fromSales,
                        Expenses = fromExpenses,
                        Profit = fromProfit
                    }
                },
                To = new AnalyticsMonthTotalsResponse
                {
                    Year = toYear,
                    Month = toMonth,
                    Totals = new AnalyticsTotalsResponse
                    {
                        Sales = toSales,
                        Expenses = toExpenses,
                        Profit = toProfit
                    }
                },
                Comparison = new AnalyticsProfitComparisonMetricsResponse
                {
                    Sales = CalcChange(fromSales, toSales),
                    Expenses = CalcChange(fromExpenses, toExpenses),
                    Profit = CalcChange(fromProfit, toProfit)
                }
            };
        }

        private static AnalyticsMetricChangeResponse CalcChange(int fromValue, int toValue)
        {
            var delta = toValue - fromValue;
            var direction = delta > 0 ? "up" : delta < 0 ? "down" : "flat";

            decimal? percentChange = null;
            if (fromValue != 0)
            {
                percentChange = (decimal)delta / Math.Abs(fromValue) * 100m;
            }

            return new AnalyticsMetricChangeResponse
            {
                Delta = delta,
                PercentChange = percentChange,
                Direction = direction
            };
        }
    }
}

