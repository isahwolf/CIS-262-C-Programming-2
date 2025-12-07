using System.Diagnostics;

//QueryInvoices, By Isaiah Wolf

namespace QueryInvoices2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Invoice[] invoices = new Invoice[]
            {
                new Invoice(83, "Electric", 7, 57.98m),
                new Invoice(24, "Power saw", 18, 99.99m),
                new Invoice(7, "Sledgehammer", 11, 21.50m),
                new Invoice(77, "Hammer", 76, 11.99m),
                new Invoice(39, "Lawn mower", 3, 79.50m),
                new Invoice(68, "Screwdriver", 106, 6.99m),
                new Invoice(56, "Jig saw", 21, 11.00m),
                new Invoice(3, "Wrench", 34, 7.50m)
            };

            var alphabetically = invoices.OrderBy(invoices => invoices.PartDescription);

            Console.WriteLine("Sorted alphabetically by PartDescription:");
            Console.WriteLine($"{"Part",-5} {"Description",-20} {"Qty",-5} {"Price",6}");
            Console.WriteLine($"{"----",-5} {"-----------",-20} {"---",-5} {"-----",6}");
            foreach (var invoice in alphabetically)
            {
                Console.WriteLine(invoice);
            }

            var over10 = invoices.Where(invoices => invoices.Price > 10).OrderByDescending(invoices => invoices.Price);

            Console.WriteLine("\nPrice over $10.00 sorted by Price descending:");
            Console.WriteLine($"{"Part",-5} {"Description",-20} {"Qty",-5} {"Price",6}");
            Console.WriteLine($"{"----",-5} {"-----------",-20} {"---",-5} {"-----",6}");
            foreach (var invoice in over10)
            {
                Console.WriteLine(invoice);
            }

            var descriptandqty = invoices.OrderBy(invoices => invoices.Quantity).Select(invoices => $"{invoices.PartDescription} {invoices.Quantity}");

            Console.WriteLine("\nConcatenation of PartDescription and Quantity from the invoices array sorted by Quantity:");
            Console.WriteLine($"{"Description",-20} {"Qty",-5}");
            Console.WriteLine($"{"-----------",-20} {"---",-5}");
            foreach (var invoice in descriptandqty)
            {
                Console.WriteLine(invoice);
            }

            var InvoiceTotal = from invoice in invoices
                         let total = invoice.Quantity * invoice.Price
                         orderby total
                         select new
                         {
                             invoice.PartDescription,
                             InvoiceTotal = total
                         };

            Console.WriteLine("\nPartDescription and Invoice Total:");
            Console.WriteLine($"{"Description",-20} {"Total",-5}");
            Console.WriteLine($"{"-----------",-20} {"-----",-5}");

            foreach (var invoice in InvoiceTotal)
            {
                Console.WriteLine($"{invoice.PartDescription,-20} {invoice.InvoiceTotal:C2}");
            }

            var totalfiltered = InvoiceTotal
                                 .Where(invoice => invoice.InvoiceTotal >= 200 && invoice.InvoiceTotal <= 500)
                                 .Select(invoice => invoice.InvoiceTotal);


            Console.WriteLine("\nInvoice Total in the range $200 to $500:");
            Console.WriteLine($"{"Total",-5}");
            Console.WriteLine($"{"-----",-5}");

            foreach (var invoice in totalfiltered)
            {
                Console.WriteLine($"{invoice:C2}");
            }
        }
    }
}
