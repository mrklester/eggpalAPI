namespace EggPalAPI.Models.Payload
{
    public class LogSalesPayload
    {
        public string EggSize { get; set; } = null!;
        public int Amount { get; set; }
        public int EggSalesCount { get; set; }
    }
}
