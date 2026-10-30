namespace EggPalAPI.Models.Response
{
    public class EggProductionStatsResponse
    {
        public string Size { get; set; } = string.Empty;
        public int Peak { get; set; }
        public decimal Average { get; set; }
        public int Lowest { get; set; }
    }
}

