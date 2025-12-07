using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAppII
{
    internal class Employee
    {
        //variables and properties
        public string Name { get; set; }

        public string Phone { get; set; }

        public double MonthlySalary { get; set; }

        public double AnnualSalary { get; set; }

        //Methods
        public void Raise()
        {
            double raiseAmount = MonthlySalary * 0.10;
            MonthlySalary += raiseAmount;
            AnnualSalary = MonthlySalary * 12;
        }
        public string ShowEmployee()
        {
            return $"{Name,-15}{Phone,10}{MonthlySalary,15:C}{AnnualSalary,15:C}";
        }

        //constructors
        public Employee(string name, string phone, double month)
        {
            Name = name;
            Phone = phone;
            MonthlySalary = month;
            AnnualSalary = MonthlySalary * 12;
        }
    }
}
