using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystemModification
{
    internal class Pieceworker : Employee
    {
        private decimal Wage { get; }

        private decimal Pieces { get; }


        public Pieceworker(string firstName, string lastName,
               string socialSecurityNumber, decimal wage,
               decimal pieces)
                : base(firstName, lastName, socialSecurityNumber)
        {
            Wage = wage;
            Pieces = pieces;
        }

        public override decimal Earnings() => Pieces * Wage;

        public override string ToString() =>
           $"\nPieceworker {base.ToString()}\n" +
           $"Pieces: {Pieces}\n" +
           $"Wage: {Wage:F2}\n";
    }
}

