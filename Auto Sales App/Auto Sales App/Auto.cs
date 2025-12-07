using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto_Sales_App
{
    internal class Auto
    {
        private double _cost;

        private static double _margin;

        public Auto(string vin, string mm, double cost)
        {
            VIN = vin;
            Cost = cost;
            MakeModel = mm;
            Margin = 0.10;
        }

        public string VIN { get; set; }
        public string MakeModel { get; set; }

        public double Cost
        {
            get
            {
                return _cost;
            }
            set
            {
                if (value >= 0)
                {
                    _cost = value;
                }
            }
        }

        public static double Margin
        {
            get 
            { 
                return _margin; 
            }
            set
            {
                if (value >= 0 && value <= 0.40)
                {
                    _margin = value;
                }
            }
        }
        public double List
        {
            get
            {
                return Cost * (1 + Margin);
            }
        }
        public double Profit
        {
            get
            {
                return List - Cost;
            }
        }

        public string ShowAuto()
        {
            return $"{VIN,-20}{MakeModel,20}{Cost,20:C}{List,20:C}{Profit,20:C}";
        }
    }
}
