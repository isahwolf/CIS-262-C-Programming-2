//EmployeeAppIII, By Isaiah Wolf
using EmployeeAppIII;

List<Employee> employees = new List<Employee> {
    new Employee("Mary Blue", 7500),
    new Employee("Bob Dylan", 1000),
    new Employee("Paul Thompson", 7000),
    new Employee("Arthur Morgan", 5000),
    new Employee("Pete Smith", 1200),
    new Employee("John Marston", 7500),
};
//displays employees before raise
ShowEmployees("Before 10% raise", employees.ToArray());

//displays employees before raise

foreach (Employee e in employees)
{
    e.Raise();
}
ShowEmployees("After 10% raise", employees.ToArray());

//loop and variables for total salaries
double monthlySum = (from e in employees
                     select e.MonthlySalary).Sum();
double annualSum = (from e in employees
                    select e.AnnualSalary).Sum();

Console.WriteLine("\nSalary Totals: ");
Console.WriteLine("Total Monthly Salary: " + monthlySum.ToString("c"));
Console.WriteLine("Total Annual Salary: " + annualSum.ToString("c"));

///////////Salary Search////////////////

double salary = 1500;
bool found = false;

var salaryMatch = from e in employees
                  where e.MonthlySalary >= salary
                  select e;
ShowEmployees("Salaries over: " + salary.ToString("c") + "/month", salaryMatch.ToArray());


if (!salaryMatch.Any())
{
    Console.WriteLine("Not Found ");
}

/////////Sequential Search////////////////

Employee emp = null;
string name = "P";
bool foundany = false;
int i;

var matches = from e in employees
              where e.Name.ToLower().StartsWith(name.ToLower())
              select e;

ShowEmployees("Results of search for employee name beginning with " + "'"+ name + "'", matches.ToArray());

emp = matches.FirstOrDefault();
i = employees.IndexOf(emp);

employees.RemoveAt(i);

ShowEmployees("Employees after removing first occurance of employee name beginning with " + "'" + name + "'" + "at index " + i, employees.ToArray());

employees.Insert(0, new Employee() { Name = "Isaiah Wolf" });

ShowEmployees("Employees after inserting myself", employees.ToArray());

ShowEmployees("Employees before increasing raise from 10%", employees.ToArray());

Employee.IncreaseRaise();

foreach (Employee e in employees)
{
    e.Raise();
}

ShowEmployees("Employees after increasing raise to 11%", employees.ToArray());



void ShowEmployees(string title, Employee[] set)
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine($"\n{"Name",-18}{"Monthly",15}{"Annual",14}");
    Console.WriteLine($"{"---------------",-18}{"---------",15}{"----------",15}");
    for (int i = 0; i < set.Count(); i++)
    {
        Console.WriteLine((i + 1) + ". " + set[i].ShowEmployee());
    }
}

