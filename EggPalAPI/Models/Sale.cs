using System;
using System.Collections.Generic;

namespace EggPalAPI.Models;

public partial class Sale
{
    public int Id { get; set; }

    public string EggSize { get; set; } = null!;

    public int Amount { get; set; }

    public int EggSalesCount { get; set; }

    public DateOnly LogData { get; set; }
}
