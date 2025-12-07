//BaseballApp, By Isaiah Wolf
using BaseballApp;

BaseballContext db = new BaseballContext();

ShowPlayers("Players sorted by batting average in ascending order: ", db.Players
    .OrderBy(p => p.BattingAverage)
    );


ShowPlayers("Players whose first names start with 'J': ", db.Players
    .Where(p => p.FirstName.StartsWith("J"))
    );


db.Players.Add(new Player() { FirstName = "Isaiah", LastName = "Wolf", BattingAverage = 0.34m });



Player me = db.Players.Where(a => a.LastName == "Wolf").First();
me.BattingAverage = 0.379m;

db.SaveChanges();
ShowPlayers("All Players after adding myself: ", db.Players);

ShowPlayers("Players with averages over 0.35: ", db.Players
    .Where(p => p.BattingAverage > 0.35m)
    );


void ShowPlayers(string title, IEnumerable<Player> players)
{
    Console.WriteLine("\n" + title);
    Console.WriteLine("ID  First Name     Last Name     BattingAverage");
    Console.WriteLine("--- -------------- ------------- ---------------");
    foreach (Player p in players)
    {
        Console.WriteLine($"{p.PlayerId,-3} {p.FirstName,-15}{p.LastName,-15}{p.BattingAverage,-15}");

    }
}