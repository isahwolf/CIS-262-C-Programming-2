using System;
using System.Collections.Generic;

namespace EmployeeAppP4;

public partial class Employee
{
    public string Id { get; set; } = null!;

    public string? Lastname { get; set; }

    public string? Firstname { get; set; }

    public string? Add1 { get; set; }

    public string? Add2 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Zip { get; set; }

    public string? Phone { get; set; }

    public string? Deptcode { get; set; }

    public DateTime? Hiredate { get; set; }

    public string? Jobcode { get; set; }

    public string? Comment { get; set; }

    public virtual ICollection<Absent> Absents { get; set; } = new List<Absent>();

    public virtual ICollection<Dependent> Dependents { get; set; } = new List<Dependent>();

    public string FullName
    {
        get => $"{Firstname} {Lastname}";
    }

}
