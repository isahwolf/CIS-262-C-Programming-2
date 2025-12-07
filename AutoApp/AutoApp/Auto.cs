using System;
using System.Collections.Generic;

namespace AutoApp;

public partial class Auto
{
    public string Vin { get; set; } = null!;

    public string Make { get; set; } = null!;

    public string Model { get; set; } = null!;

    public decimal Cost { get; set; }

    public decimal? Year { get; set; }

    public decimal Price
    {
        get => Cost * 1.10m;
    }

    public string MakeModel
    {
        get => $"{Make}/{Model}";
    }
}
