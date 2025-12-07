//Payroll System Modification, By Isaiah Wolf

using PayrollSystemModification;

List<Employee> emps = new List<Employee>()
{
    new CommissionEmployee("Arthur", "Morgan","777-77-7777", 12000.00M, .09M),
    new BasePlusCommissionEmployee("Dutch", "Van Der Linde","555-55-5555", 7500.00M, .02M, 175.00M),
    new Pieceworker("John", "Daniels", "444-44-4444", 37.0M, 23.0M)
};

foreach (Employee emp in emps)
{
    Console.Write(emp.ToString());
    Console.WriteLine($"Earnings: {emp.Earnings():C}\n");
}
