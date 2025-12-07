using System;
using System.Collections.Generic;

namespace BaseballApp;

public partial class Player
{
    public int PlayerId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public decimal BattingAverage { get; set; }
}
