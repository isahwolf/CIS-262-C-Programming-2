using System;
using System.Collections.Generic;

namespace EmployeeAppP4;

public partial class Absent
{
    public string Id { get; set; } = null!;

    public DateTime Absdate { get; set; }

    public double? Hours { get; set; }

    public string? Excused { get; set; }

    public virtual Employee IdNavigation { get; set; } = null!;
}
