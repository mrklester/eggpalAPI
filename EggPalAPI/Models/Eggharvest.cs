using System;
using System.Collections.Generic;

namespace EggPalAPI.Models;

public partial class Eggharvest
{
    public int Id { get; set; }

    public DateOnly HarvestDate { get; set; }

    public int Small { get; set; }

    public int Medium { get; set; }

    public int Large { get; set; }

    public int Xlarge { get; set; }

    public int TotalQuantity { get; set; }
}
