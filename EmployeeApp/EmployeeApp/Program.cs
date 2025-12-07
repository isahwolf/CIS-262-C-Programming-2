// See https://aka.ms/new-console-template for more information
//EmployeeApp, By Isaiah Wolf
using EmployeeApp;

Employee[] employees = { 
    new Employee("Mary", 6184006780, 7500),
    new Employee("Bob", 6185676777, 4300),
    new Employee("John", 6187900987, 8700),

};

ShowAllEmployees();

Console.WriteLine("\nAfter 10% raise\n");

foreach (Employee e in employees)
{
    e.Raise();
}
ShowAllEmployees();

void ShowAllEmployees()
{
    Console.WriteLine($"\n{"Name",-15}{"Phone",-10}{"Monthly",15}{"Annual",15}");
    Console.WriteLine($"{"----",-15}{"----------",10}{"---------",15}{"---------",15}");
    foreach (Employee e in employees)
    {
        Console.WriteLine(e.ShowEmployee());
    }
}