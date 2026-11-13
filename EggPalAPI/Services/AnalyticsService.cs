using EggPalAPI.Models.Response;
using EggPalAPI.Repository;

namespace EggPalAPI.Services
{
    public class AnalyticsService
    {
        private readonly AnalyticsRepository _analyticsRepository;
        private static readonly string[] EggSizes = new[] { "small", "medium", "large", "xlarge" };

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

        public AnalyticsEggProductionComparisonResponse GetEggProductionComparison(int fromYear, int fromMonth, int toYear, int toMonth)
        {
            var fromRows = _analyticsRepository.GetEggProductionMetricsBySizeForMonth(fromYear, fromMonth);
            var toRows = _analyticsRepository.GetEggProductionMetricsBySizeForMonth(toYear, toMonth);

            return new AnalyticsEggProductionComparisonResponse
            {
                From = new AnalyticsEggProductionMonthMetricsResponse
                {
                    Year = fromYear,
                    Month = fromMonth,
                    Sizes = NormalizeSizeMetrics(fromRows)
                },
                To = new AnalyticsEggProductionMonthMetricsResponse
                {
                    Year = toYear,
                    Month = toMonth,
                    Sizes = NormalizeSizeMetrics(toRows)
                }
            };
        }

        public AnalyticsEggInventoryLeftResponse GetEggInventoryLeft()
        {
            var row = _analyticsRepository.GetEggInventoryLeft();
            return new AnalyticsEggInventoryLeftResponse
            {
                TotalEggsHarvested = row.TotalEggsHarvested,
                TotalEggsSold = row.TotalEggsSold,
                EggsLeft = row.EggsLeft
            };
        }

        private static List<AnalyticsEggProductionSizeMetricsResponse> NormalizeSizeMetrics(List<EggProductionSizeMetricsRow> rows)
        {
            var dict = rows
                .GroupBy(r => (r.Size ?? string.Empty).Trim().ToLowerInvariant())
                .ToDictionary(g => g.Key, g => g.First());

            var result = new List<AnalyticsEggProductionSizeMetricsResponse>(EggSizes.Length);

            foreach (var size in EggSizes)
            {
                if (dict.TryGetValue(size, out var row))
                {
                    result.Add(new AnalyticsEggProductionSizeMetricsResponse
                    {
                        Size = size,
                        Peak = row.Peak,
                        Average = row.Average,
                        Lowest = row.Lowest,
                        Total = row.Total
                    });
                }
                else
                {
                    result.Add(new AnalyticsEggProductionSizeMetricsResponse
                    {
                        Size = size,
                        Peak = 0,
                        Average = 0m,
                        Lowest = 0,
                        Total = 0
                    });
                }
            }

            return result;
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

