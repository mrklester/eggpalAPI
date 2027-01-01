namespace EggPalAPI.Models.Response
{
    public class HarvestHistoryItemResponse
    {
        public int Id { get; set; }
        public string Date { get; set; } = string.Empty; // YYYY-MM-DD
        public int Small { get; set; }
        public int Medium { get; set; }
        public int Large { get; set; }
        public int Xlarge { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class SalesHistoryItemResponse
    {
        public int Id { get; set; }
        public string Date { get; set; } = string.Empty; // YYYY-MM-DD
        public string EggSize { get; set; } = string.Empty;
        public int Amount { get; set; }
    }

    public class EggLossHistoryItemResponse
    {
        public int Id { get; set; }
        public string Date { get; set; } = string.Empty; // YYYY-MM-DD
        public string EggSize { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class ExpensesHistoryItemResponse
    {
        public int Id { get; set; }
        public string Date { get; set; } = string.Empty; // YYYY-MM-DD
        public string Category { get; set; } = string.Empty;
        public int Amount { get; set; }
    }
}

