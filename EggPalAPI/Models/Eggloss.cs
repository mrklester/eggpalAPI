using System;

namespace EggPalAPI.Models;

/// <summary>Eggs that left stock without being sold.</summary>
public partial class Eggloss
{
    public int Id { get; set; }

    public string EggSize { get; set; } = null!;

    public string Reason { get; set; } = null!;

    public int Quantity { get; set; }

    public DateOnly LogDate { get; set; }
}
