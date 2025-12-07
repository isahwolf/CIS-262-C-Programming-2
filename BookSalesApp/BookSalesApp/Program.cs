//Book Sales App, By Isaiah Wolf

using BookSalesApp;

Book[] books =
{
    new Book("Crossing the River With Dogs", 19, 54.95),
    new Book("Practical Computing", 54, 51.68),
    new Book("Microsoft Windows MS-DOS Command Line", 12, 36.95),
    new Book("Windows 8, Introductory", 40, 77.95),
    new Book("Microsoft Windows 8: Introductory Concepts", 15, 47.95),
    new Book("Windows Command Line", 36, -110.0),
    new Book("A Guide to Helpdesk Concepts", 27, 77.95),
    new Book("Microsoft Windows 8: Intermediate", 28, 73.0),
};
Console.WriteLine("\nAll Books:");
ShowAllBooks();


void ShowAllBooks()
{
    Console.WriteLine($"\n{"Title",-45}{"Quantity",19}{"Cost",12}{"Inventory",22}");
    Console.WriteLine($"{"-----------------------",-45}{"--------",19}{"------",14}{"---------",20}");

    int bookNumber = 1;
    foreach (Book b in books)
    {
        Console.WriteLine($"{bookNumber + ".",-3}{b.ShowBook()}");
        bookNumber++;
    }
}

double value = 2000;
bool found = false;
int foundBookNumber = 1;

Console.WriteLine("\nBooks with an inventory value at or above " + value.ToString("c"));
Console.WriteLine($"\n{"Title",-45}{"Quantity",19}{"Cost",12}{"Inventory",22}");
Console.WriteLine($"{"-----------------------",-45}{"--------",19}{"------",14}{"---------",20}");

for (int i = 0; i < books.Length; i++)
{
    if (books[i].InventoryValue >= value)
    {
        Console.WriteLine($"{foundBookNumber + ".",-3}{books[i].ShowBook()}");
        found = true;
        foundBookNumber++;
    }
}
if (!found)
{
    Console.WriteLine("Not Found ");
}