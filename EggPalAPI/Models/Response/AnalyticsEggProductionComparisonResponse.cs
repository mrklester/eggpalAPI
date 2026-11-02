namespace EggPalAPI.Models.Response
{
    public class AnalyticsEggProductionComparisonResponse
    {
        public AnalyticsEggProductionMonthMetricsResponse From { get; set; } = new AnalyticsEggProductionMonthMetricsResponse();
        public AnalyticsEggProductionMonthMetricsResponse To { get; set; } = new AnalyticsEggProductionMonthMetricsResponse();
    }

    public class AnalyticsEggProductionMonthMetricsResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<AnalyticsEggProductionSizeMetricsResponse> Sizes { get; set; } = new List<AnalyticsEggProductionSizeMetricsResponse>();
    }

    public class AnalyticsEggProductionSizeMetricsResponse
    {
        public string Size { get; set; } = string.Empty; // "small" | "medium" | "large" | "xlarge"
        public int Peak { get; set; }
        public decimal Average { get; set; }
        public int Lowest { get; set; }
        public int Total { get; set; }
    }
}

