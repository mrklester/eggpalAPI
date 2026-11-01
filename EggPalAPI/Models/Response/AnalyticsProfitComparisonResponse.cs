namespace EggPalAPI.Models.Response
{
    public class AnalyticsProfitComparisonResponse
    {
        public AnalyticsMoneyMetaResponse Currency { get; set; } = new AnalyticsMoneyMetaResponse();
        public AnalyticsMonthTotalsResponse From { get; set; } = new AnalyticsMonthTotalsResponse();
        public AnalyticsMonthTotalsResponse To { get; set; } = new AnalyticsMonthTotalsResponse();
        public AnalyticsProfitComparisonMetricsResponse Comparison { get; set; } = new AnalyticsProfitComparisonMetricsResponse();
    }

    public class AnalyticsMoneyMetaResponse
    {
        public string Code { get; set; } = "PHP";
        public string Symbol { get; set; } = "₱";
        /// <summary>
        /// "major" = pesos, "minor" = centavos
        /// </summary>
        public string AmountUnit { get; set; } = "major";
    }

    public class AnalyticsMonthTotalsResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public AnalyticsTotalsResponse Totals { get; set; } = new AnalyticsTotalsResponse();
    }

    public class AnalyticsTotalsResponse
    {
        public int Sales { get; set; }
        public int Expenses { get; set; }
        public int Profit { get; set; }
    }

    public class AnalyticsProfitComparisonMetricsResponse
    {
        public AnalyticsMetricChangeResponse Sales { get; set; } = new AnalyticsMetricChangeResponse();
        public AnalyticsMetricChangeResponse Expenses { get; set; } = new AnalyticsMetricChangeResponse();
        public AnalyticsMetricChangeResponse Profit { get; set; } = new AnalyticsMetricChangeResponse();
    }

    public class AnalyticsMetricChangeResponse
    {
        public int Delta { get; set; }
        public decimal? PercentChange { get; set; }
        /// <summary>
        /// "up", "down", or "flat"
        /// </summary>
        public string Direction { get; set; } = "flat";
    }
}

