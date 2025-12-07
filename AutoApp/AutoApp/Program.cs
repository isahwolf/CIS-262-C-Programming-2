//AutoApp, By Isaiah Wolf

using AutoApp;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;


var db = new AutoContext();

var autos = db.Autos;

ShowAutos("All Autos: ", autos);

var distinctMakes = db.Autos
    .Select(a => a.Make)
    .Distinct()
    .ToList();

Console.WriteLine("\nDistinct Makes:");
foreach (var make in distinctMakes)
{
    Console.WriteLine(make);
}

var yearDescend = db.Autos
    .OrderByDescending(a => a.Year);

ShowAutos("All Autos by Descending Year: ", yearDescend);

var fords = db.Autos
    .Where(a => a.Make == "Ford");

var fordsOlder = db.Autos
    .Where(a => a.Make == "Ford" && a.Year <= 2000);

var fordsOver10 = db.Autos
    .Where(a => a.Make == "Ford" && a.Cost >= 10000);


ShowAutos("All Fords: ", fords);
ShowAutos("Older Fords: ", fordsOlder);
ShowAutos("Fords Over $10,000: ", fordsOver10);

var fordsCost = fords
    .Select(a => a.Cost)
    .Sum();

Console.WriteLine($"\nSum of Cost of all Fords: {fordsCost:c}");

//var match = db.Autos
//    .ToList()
//    .Where(a => a.Vin == "1234567890123456");

//Auto aut = match.FirstOrDefault();
//int i = autos.ToList().IndexOf(aut);


//if (match.Any())
//{
//    autos.Remove(aut);
//}
//else
//{
//    autos.Add(new Auto() 
//    { 
//        Year = 2020,
//        Make = "Ford",
//        Model = "Fusion",
//        Vin = "1234567890123456",
//        Cost = 28000
//    });
//}
var existingAuto = db.Autos.FirstOrDefault(a => a.Vin == "1234567890123456");

if (existingAuto != null)
{
    db.Autos.Remove(existingAuto);
}
else
{
    db.Autos.Add(new Auto()
    {
        Year = 2020,
        Make = "Ford",
        Model = "Fusion",
        Vin = "1234567890123456",
        Cost = 28000
    });
}

db.SaveChanges();

var fordsNewCost = fords
    .Select(a => a.Cost)
    .Sum();

Console.WriteLine($"\nSum of Cost of all Fords: {fordsNewCost:c}");


void ShowAutos(string title, IEnumerable<Auto> set)
{
    Console.WriteLine($"\n {title}");
    Console.WriteLine($" {"Year",-5} {"MakeModel",-25} {"Cost",10} {"Price",10}");
    Console.WriteLine($" {"----",-5} {"---------",-25} {"----",10} {"-----",10}");
    foreach (var a in set)
    {
        Console.WriteLine($" {a.Year,-5} {a.MakeModel,-25} {a.Cost,10:C} {a.Price,10:C}");
    }

}