using Microsoft.Identity.Client;

namespace EggPalAPI.Models.Payload
{
    public class LogExpensesPayload
    {
        public int Amount { get; set; }

        public string Category { get; set; } 
    }
}
