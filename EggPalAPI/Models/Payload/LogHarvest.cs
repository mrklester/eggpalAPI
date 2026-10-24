using Microsoft.Identity.Client;

namespace EggPalAPI.Models.Payload
{
    public class LogHarvest
    {
        public int Small { get; set; }

        public int Medium { get; set; } 

        public int Large { get; set; }

        public int XLarge { get; set; } 

    }
}
