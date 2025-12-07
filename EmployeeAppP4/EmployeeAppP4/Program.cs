//EmployeeAppP4, By Isaiah Wolf
using EmployeeAppP4;


var db = new EmployeeContext();

var employees = db.Employees;

//Distinct Department Codes
var distinctCodes = db.Employees
    .Select(e => e.Deptcode)
    .Distinct()
    .ToList();

Console.WriteLine("Distinct Department Codes:");
foreach (var code in distinctCodes)
{
    Console.WriteLine(code);
}

//nEmployees with phone numbers in the 618 narea code
var employees618 = db.Employees
    .ToList()
    //Keep showing error saying 'phone may be null' Had to look up because I couldn't figure it out
    .Where(e => !string.IsNullOrEmpty(e.Phone) && e.Phone.StartsWith("618"))
    .Select(e => new { e.FullName, e.Deptcode })
    .OrderBy(e => e.FullName);

Console.WriteLine("\nEmployees with phone numbers in the 618 narea code in alphabetical order:");
if (employees618.Any())
{
    foreach (var employee in employees618)
    {
        Console.WriteLine($"Name: {employee.FullName}, Department Code: {employee.Deptcode}");
    }
}
else
{
    Console.WriteLine("No employees found with phone numbers in the 618 area code.");
}

var SLCodes = db.Employees
    .ToList()
    .Where(e => e.Deptcode == "SL")
    .Select(e => new { e.FullName, e.Deptcode });


Console.WriteLine("\nEmployees in the SL Department:");
if (SLCodes.Any())
{
    foreach (var employee in SLCodes)
    {
        Console.WriteLine($"Name: {employee.FullName}, Department Code: {employee.Deptcode}");
    }
}
else
{
    Console.WriteLine("No employees found in the SL Department.");
}

db.SaveChanges();

var thomas = employees.Where(e => e.Id == "A0032").First();
thomas.Deptcode = "MK";

//employees.Add(new Employee()
//{
//    Firstname = "Isaiah",
//    Lastname = "Wolf",
//    Id = "A0062",
//    Deptcode = "SL"
//});

var me = employees.Where(s => s.Firstname == "Isaiah").FirstOrDefault();
if (me != null)
{
    employees.Remove(me);
}
else
{
    Console.WriteLine("\nNothing to Remove");
}

db.SaveChanges();

Console.WriteLine("\nEmployees in the SL Department:");
if (SLCodes.Any())
{
    foreach (var employee in SLCodes)
    {
        Console.WriteLine($"Name: {employee.FullName}, Department Code: {employee.Deptcode}");
    }
}
else
{
    Console.WriteLine("No employees found in the SL Department.");
}