using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Xml.Linq;

namespace BookSalesApp
{
    internal class Book
    {
        //variables and properties

        public string Title { get; set; }

        public double Quantity { get; set; }

        public double _Cost;

        public double Cost
        {
            get { return _Cost; }
            set 
            {
                if (value > 0)
                {
                    _Cost = value;
                }
                else
                {
                    _Cost = 0;
                }
            }
        }

        public double InventoryValue { get; set; }

        //Methods
        public string ShowBook()
        {
            return $"{Title,-45}{Quantity,10}{Cost,20:C}{InventoryValue,20:C}";
        }
        //Constructors
        public Book(string title, double quantity,  double cost)
        {
            Title = title;
            Quantity = quantity;
            Cost = cost;
            InventoryValue = Quantity * Cost;
        }
    }
}
