using System;
using System.Collections.Generic;

namespace EmployeeAppP4;

public partial class Dependent
{
    public string Empid { get; set; } = null!;

    public string Depname { get; set; } = null!;

    public DateTime? Birthday { get; set; }

    public virtual Employee Emp { get; set; } = null!;
}
