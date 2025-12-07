//EmployeeAppII, By Isaiah Wolf
using EmployeeAppII;

Employee[] employees = {
    new Employee("Mary Blue", "(618) 400-6780", 7500),
    new Employee("Bob Dylan", "(618) 567-6777", 1000),
    new Employee("Paul Thompson", "(618) 790-0987", 7000),
    new Employee("Arthur Morgan", "(618) 800-4823", 5000),
    new Employee("Pete Smith", "(618) 444-1962", 1200),
    new Employee("John Marston", "(618) 292-0087", 7500),
};
//displays employees before raise
Console.WriteLine("\nBefore 10% raise");
ShowAllEmployees();

//displays employees before raise
Console.WriteLine("\nAfter 10% raise");

foreach (Employee e in employees)
{
    e.Raise();
}
ShowAllEmployees();

//method that contains info and loop for the employees
void ShowAllEmployees()
{
    Console.WriteLine($"\n{"Name",-18}{"Phone",10}{"Monthly",18}{"Annual",14}");
    Console.WriteLine($"{"---------------",-18}{"--------------",10}{"---------",15}{"----------",15}");

    int employeeNumber = 1;
    foreach (Employee e in employees)
    {
        Console.WriteLine($"{employeeNumber + ".", -3}{e.ShowEmployee()}");
        employeeNumber++;
    }
}
//loop and variables for total salaries
double monthlySum = 0;
double annualSum = 0;

foreach (var e in employees)
{
    monthlySum += e.MonthlySalary;
    annualSum += e.AnnualSalary;

}
Console.WriteLine("\nSalary Totals: ");
Console.WriteLine("Total Monthly Salary: " + monthlySum.ToString("c"));
Console.WriteLine("Total Annual Salary: " + annualSum.ToString("c"));

/////////Salary Search////////////////

double salary = 1500;
bool found = false;

Console.WriteLine("\nSalaries over " + salary.ToString("c") + "/month");

Console.WriteLine($"{"Name",-18}{"Phone",10}{"Monthly",18}{"Annual",14}");
Console.WriteLine($"{"---------------",-18}{"--------------",10}{"---------",15}{"----------",15}");
for (int i = 0; i < employees.Length; i++)
{
    if (employees[i].MonthlySalary >= salary)
    {
        Console.WriteLine(employees[i].ShowEmployee());
        found = true;
    }
}

if (!found)
{
    Console.WriteLine("Not Found ");
}

/////////Sequential Search////////////////

string name = "P";
bool foundany = false;

Console.WriteLine("\nResults of sequential, case insensitive search for: " + name);

Console.WriteLine($"{"Name",-18}{"Phone",10}{"Monthly",18}{"Annual",14}");
Console.WriteLine($"{"---------------",-18}{"--------------",10}{"---------",15}{"----------",15}");

for (int n = employees.Length - 1; n >-0; n--)
{
    if (employees[n].Name.ToLower().Contains(name.ToLower()))
    {
        Console.WriteLine($"{n + 1}. {employees[n].ShowEmployee()}");
        foundany = true;
    }
}

if (!foundany)
{
    Console.WriteLine("Not Found ");
}





