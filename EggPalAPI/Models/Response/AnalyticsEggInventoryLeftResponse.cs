namespace EggPalAPI.Models.Response
{
    public class AnalyticsEggInventoryLeftResponse
    {
        public int TotalEggsHarvested { get; set; }
        public int TotalEggsSold { get; set; }
        /// <summary>Broken, eaten or given-away eggs.</summary>
        public int TotalEggsLost { get; set; }
        public int EggsLeft { get; set; }
        /// <summary>Sales saved without an egg count. Their eggs are not subtracted.</summary>
        public int SalesWithoutEggCount { get; set; }
        public List<AnalyticsEggInventorySizeResponse> Sizes { get; set; } = new List<AnalyticsEggInventorySizeResponse>();
    }

    public class AnalyticsEggInventorySizeResponse
    {
        public string Size { get; set; } = string.Empty; // "small" | "medium" | "large" | "xlarge"
        public int Harvested { get; set; }
        public int Sold { get; set; }
        public int Lost { get; set; }
        public int Left { get; set; }
    }
}

