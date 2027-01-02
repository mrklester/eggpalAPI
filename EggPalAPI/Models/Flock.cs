using System;

namespace EggPalAPI.Models;

/// <summary>The group of chickens on the farm. The app keeps one row.</summary>
public partial class Flock
{
    public int Id { get; set; }

    public DateOnly ArrivalDate { get; set; }
}
