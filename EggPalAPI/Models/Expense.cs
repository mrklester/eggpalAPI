using System;
using System.Collections.Generic;

namespace EggPalAPI.Models;

public partial class Expense
{
    public int Id { get; set; }

    public string Category { get; set; } = null!;

    public int Amount { get; set; }

    public DateOnly LogDate { get; set; }
}
