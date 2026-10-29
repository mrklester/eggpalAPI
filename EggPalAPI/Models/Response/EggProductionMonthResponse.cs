namespace EggPalAPI.Models.Response
{
    public class EggProductionTotalsResponse
    {
        public int Small { get; set; }
        public int Medium { get; set; }
        public int Large { get; set; }
        public int Xlarge { get; set; }
    }

    public class EggProductionDayResponse
    {
        // ISO date string (YYYY-MM-DD) to match frontend expectation
        public string Date { get; set; } = string.Empty;
        public EggProductionTotalsResponse Totals { get; set; } = new EggProductionTotalsResponse();
    }

    public class EggProductionMonthResponse
    {
        // Month number 1-12
        public int Month { get; set; }
        public List<EggProductionDayResponse> Days { get; set; } = new List<EggProductionDayResponse>();
    }
}

