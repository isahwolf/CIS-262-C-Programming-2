//Exam3, by Isaiah Wolf

using Exam3;

List<Vehicle> vehicles = new List<Vehicle>()
{
    new Bicycle("Bicycle", 60, 150),
    new Auto("Cadillac", 60, 20),
    new PHEV("Chevy Volt", 60, 40, 39)
};


Console.WriteLine("");
Console.WriteLine("Vehicle              Hours      Gallons       Cost");
Console.WriteLine("------------------- --------- ---------- ---------");


foreach (Vehicle v in vehicles)
{

    if (v is Auto auto)
    {
        Console.WriteLine($"{v.Name,-20} {v.Hours,8:F2} {auto.Gallons,10:F2} {auto.Cost,9:C}");
    }
    else
    {
        Console.WriteLine($"{v.Name,-20} {v.Hours,8:F2}");
    }
}