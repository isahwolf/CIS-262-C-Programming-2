using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystemModification
{
    public abstract class Employee
    {
        //not having set means it is read only

        public string FirstName { get; }
        public string LastName { get; }
        public string SocialSecurityNumber { get; }


        public Employee(string firstName, string lastName,
           string socialSecurityNumber)
        {
            // implicit call to object constructor occurs here             
            FirstName = firstName;
            LastName = lastName;
            SocialSecurityNumber = socialSecurityNumber;
        }

        public override string ToString() =>
           $"employee: {FirstName} {LastName}\n" +
           $"Social security number: {SocialSecurityNumber}";
        //abstract enables you to create classes and class members that are incomplete and must be implemented in a derived class.
        public abstract decimal Earnings();

    }
}
