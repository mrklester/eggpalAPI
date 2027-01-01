namespace EggPalAPI.Models.Payload
{
    public class LogEggLossPayload
    {
        /// <summary>"small" | "medium" | "large" | "xlarge"</summary>
        public string EggSize { get; set; } = string.Empty;

        /// <summary>"broken" | "eaten" | "given away"</summary>
        public string Reason { get; set; } = string.Empty;

        public int Quantity { get; set; }
    }
}
