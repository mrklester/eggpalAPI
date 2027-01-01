namespace EggPalAPI.Models.Response
{
    /// <summary>Egg totals per size for one month. Months without logs are returned with zeros.</summary>
    public class AnalyticsEggProductionTrendMonthResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        /// <summary>Number of different days that have a harvest record.</summary>
        public int DaysLogged { get; set; }
        public int Small { get; set; }
        public int Medium { get; set; }
        public int Large { get; set; }
        public int Xlarge { get; set; }
    }
}
