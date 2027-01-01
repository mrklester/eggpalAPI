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
            var harvested = _analyticsRepository.GetEggsHarvestedBySize();
            var sold = _analyticsRepository.GetEggsSoldBySize();
            var lost = _analyticsRepository.GetEggsLostBySize();
            var totalLost = lost.Values.Sum();

            return new AnalyticsEggInventoryLeftResponse
            {
                TotalEggsHarvested = row.TotalEggsHarvested,
                TotalEggsSold = row.TotalEggsSold,
                TotalEggsLost = totalLost,
                EggsLeft = row.EggsLeft - totalLost,
                SalesWithoutEggCount = _analyticsRepository.CountSalesWithoutEggCount(),
                Sizes = EggSizes.Select(size =>
                {
                    var sizeHarvested = harvested.GetValueOrDefault(size);
                    var sizeSold = sold.GetValueOrDefault(size);
                    var sizeLost = lost.GetValueOrDefault(size);

                    return new AnalyticsEggInventorySizeResponse
                    {
                        Size = size,
                        Harvested = sizeHarvested,
                        Sold = sizeSold,
                        Lost = sizeLost,
                        Left = sizeHarvested - sizeSold - sizeLost
                    };
                }).ToList()
            };
        }

        /// <summary>Totals per month, oldest first, ending with the given month.</summary>
        public List<AnalyticsEggProductionTrendMonthResponse> GetEggProductionTrend(int year, int month, int months)
        {
            var endExclusive = new DateOnly(year, month, 1).AddMonths(1);
            var start = endExclusive.AddMonths(-months);

            var byMonth = _analyticsRepository.GetEggProductionByMonth(start, endExclusive)
                .ToDictionary(m => (m.Year, m.Month));

            return Enumerable.Range(0, months)
                .Select(offset => start.AddMonths(offset))
                .Select(date => byMonth.GetValueOrDefault((date.Year, date.Month))
                    ?? new AnalyticsEggProductionTrendMonthResponse { Year = date.Year, Month = date.Month })
                .ToList();
        }

        public AnalyticsEggPriceInputsResponse GetEggPriceInputs(int year, int month)
        {
            var start = new DateOnly(year, month, 1);
            var endExclusive = start.AddMonths(1);

            var production = _analyticsRepository.GetEggProductionByMonth(start, endExclusive).FirstOrDefault();
            var (salesAmount, eggsSold) = _analyticsRepository.GetCountedSales(start, endExclusive);

            return new AnalyticsEggPriceInputsResponse
            {
                FeedExpenses = _analyticsRepository.GetFeedExpenses(start, endExclusive),
                DaysLogged = production?.DaysLogged ?? 0,
                EggsHarvested = production == null
                    ? 0
                    : production.Small + production.Medium + production.Large + production.Xlarge,
                SalesAmount = salesAmount,
                EggsSold = eggsSold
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

