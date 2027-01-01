namespace EggPalAPI.Models.Response
{
    /// <summary>One month of logged data used to fill the egg price calculator.</summary>
    public class AnalyticsEggPriceInputsResponse
    {
        public int FeedExpenses { get; set; }
        /// <summary>Number of different days that have a harvest record.</summary>
        public int DaysLogged { get; set; }
        public int EggsHarvested { get; set; }
        /// <summary>Money from sales that have an egg count, so price per egg stays correct.</summary>
        public int SalesAmount { get; set; }
        public int EggsSold { get; set; }
    }
}
