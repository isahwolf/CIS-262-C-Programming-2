//QueryInvoices, by Isaiah Wolf
using QueryInvoices;

Invoice[] invoices = new Invoice[]
{
         new Invoice(83, "Electric", 7, 57.98m),
         new Invoice(24, "Power Saw", 18, 99.99m),
         new Invoice(7, "Sledgehammer", 11, 21.5m),
         new Invoice(77, "Hammer", 76, 11.99m),
         new Invoice(39, "Lawn Mower", 3, 79.5m),
         new Invoice(68, "Screwdriver", 106, 6.99m),
         new Invoice(56, "Jig saw", 21, 11.00m),
         new Invoice(3, "Wrench", 21, 7.50m)
};



var alphabet = from i in invoices
               orderby i.PartDescription
               select i;

Console.WriteLine("Sorted alphabetically");
ShowInvoice(alphabet);



var overten = from i in invoices
              where i.Price > 10.00m
              select i;

Console.WriteLine("\nItems with price over $10.00");
ShowInvoice(overten);



var concatenation = from i in invoices
                    orderby i.Quantity
                    select $"{i.PartDescription,-20} {i.Quantity,-5}";

Console.WriteLine("\nPart description and quantity, sorted by quantity");
Console.WriteLine();
Console.WriteLine($"{"Description",-20}{"Quantity",-5}");
Console.WriteLine($"{"-----------",-20}{"--------",-5}");
ShowStrings(concatenation);



var anonymous = from i in invoices
                let total = i.Quantity * i.Price
                orderby total
                select new {PartDescription =  i.PartDescription, InvoiceTotal = total};

Console.WriteLine("\nPart description and invoice total, sorted by invoice total between $200 to $500");
Console.WriteLine();
Console.WriteLine($"{"Description",-20}{"Invoice Total",-5}");
Console.WriteLine($"{"-----------",-20}{"-------------",-5}");
foreach (var i in anonymous)
{
    if (i.InvoiceTotal > 200 && i.InvoiceTotal < 500)
    {
        Console.WriteLine($"{i.PartDescription,-20}{i.InvoiceTotal,-5}");
    }
}





void ShowInvoice(IEnumerable<Invoice> set)
{
    Console.WriteLine();
    Console.WriteLine($"{"#",-5}{"Description",-20}{"Quantity",-5}{"Price",7}");
    Console.WriteLine($"{"---",-5}{"-----------",-20}{"--------",-5}{"-----",7}");
    Console.WriteLine();
    foreach (Invoice i in set)
    {
        Console.WriteLine(i.ToString());
    }
}

void ShowStrings(IEnumerable<string> set)
{
    foreach (string v in set)
    {
        Console.WriteLine(v.ToString());
    }
}
