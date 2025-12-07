using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAppIII
{
    internal class Employee
    {
        //variables and properties

        public static double _raisePercentage = 0.10;

        public static double RaisePercentage
        {
            get 
            { 
                return _raisePercentage; 
            }
            set 
            { 
                _raisePercentage = value; 
            }
        }

        public string Name { get; set; }

        public double MonthlySalary { get; set; }

        public double AnnualSalary { get; set; }


        //Methods
        public void Raise()
        {
            double raiseAmount = MonthlySalary * RaisePercentage;
            MonthlySalary += raiseAmount;
            AnnualSalary = MonthlySalary * 12;
        }
        public string ShowEmployee()
        {
            return $"{Name,-15}{MonthlySalary,15:C}{AnnualSalary,15:C}";
        }
        
        public static void IncreaseRaise()
        {
            RaisePercentage += 0.01;
        }

        //constructors
        public Employee(string name, double month)
        {
            Name = name;
            MonthlySalary = month;
            AnnualSalary = MonthlySalary * 12;
        }

        public Employee()
        {
            Name = "Biff Arfus";
            MonthlySalary = 0;
            AnnualSalary = MonthlySalary * 12;
        }
    }
}
