//Auto Sales App, By Isaiah Wolf

using Auto_Sales_App;

List<Auto> autos = new List<Auto>
{
    new Auto("7JDUE736SJDMKIDHS", "Honda Civic", 11800),
    new Auto("3KFKLSO93MN4K3H2D", "Jeep Liberty", 22000),
    new Auto("2DKSLU93K2KDIUSKR", "Ford Taurus", 22500),
    new Auto("0KS73HSMJFHCGEGS2", "Saturn Ion 2", 6375),
    new Auto("111JDISLANEUS3203", "Chevrolet Chevelle SS", 5400),
    new Auto("2K394DJSLIDJSN45K", "Honda Civic", 2900),
    new Auto("LK45JMDNABBE4IWKE", "Jaguar", 2330),
    new Auto("9OUEIWJQNSJRUE3J1", "Dodge Nitro SXT", 22740),
    new Auto("66KD3849DJ7WY3HWS", "Honda Civic", 3782),
    new Auto("JJKW45NCBXVSLO3WS", "Ford Taurus", 2120)
};

var sortPrice = from a in autos
                orderby a.Cost descending
                select a;


Console.WriteLine("Part 1 - VIN and Make/Model sorted by price:");
Console.WriteLine($"\n{"VIN",-20}{"Make/Model",20}");
Console.WriteLine($"{"---",-20}{"----------",20}");
foreach (var a in sortPrice)
{
    
    Console.WriteLine($"{a.VIN,-20}{a.MakeModel,20}");
};


var hondas = from a in autos
             where a.MakeModel == "Honda Civic"
             select a;

ShowAutos("Part 2 - Honda Civics:", hondas.ToArray());


int cntHonda = hondas.Count();
Console.WriteLine("\nPart 3 - Number of Honda Civics in Stocks: " + cntHonda.ToString());
if (hondas.Any())
{
    var avgHonda = (from a in hondas
                    select a.List).Average();
    Console.WriteLine("Average Honda Civic list price: " + avgHonda.ToString("C"));
}
else
{
    Console.WriteLine("No Hondas Found.");
}


Auto lastHonda = hondas.Last();
autos.Remove(lastHonda);
autos.Insert(0, lastHonda);

ShowAutos("Part 4 - Honda Civics (after changing position:", hondas.ToArray());


var profits = (from a in hondas
              select a.Profit).Sum();

Console.WriteLine("\nPart 5 - Sum of profits: " + profits.ToString("C"));


Auto.Margin = 0.15;

var newProfits = (from a in hondas
                  select a.Profit).Sum();
Console.WriteLine("\nPart 6 - Sum of profits after margin increase to 15%: " + newProfits.ToString("C"));



void ShowAutos(string title, Auto[] set)
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine($"\n{"VIN",-20}{"Make/Model",20}{"Cost",20}{"List",20}{"Profit",20}");
    Console.WriteLine($"{"---",-20}{"----------",20}{"----",20}{"----",20}{"------",20}");
    foreach (var a in set)
    {
        Console.WriteLine(a.ShowAuto());
    }
};