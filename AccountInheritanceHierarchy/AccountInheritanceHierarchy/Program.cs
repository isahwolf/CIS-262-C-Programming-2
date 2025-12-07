//Account Inheritance Hierarchy, Isaiah Wolf
using AccountInheritanceHierarchy;

Console.WriteLine("General Account:");

Account account = new Account(100);
Console.WriteLine("\nGeneral Account balance: $" + account.Balance);

Console.WriteLine("Debiting $150 to General Account");
account.Debit(150);
Console.WriteLine("General Account balance: $" + account.Balance);

Console.WriteLine("Debiting $70 to General Account");
account.Debit(70);
Console.WriteLine("General Account balance: $" + account.Balance);

Console.WriteLine("Crediting $30 to General Account");
account.Credit(30);
Console.WriteLine("General Account balance: $" + account.Balance);

Console.WriteLine("\nSavings Account:");

SavingsAccount savingsAccount = new SavingsAccount(200, 5);
Console.WriteLine("\nSavings Account balance: $" + savingsAccount.Balance);

Console.WriteLine("Debiting $250 to Savings Account");
savingsAccount.Debit(250);
Console.WriteLine("Savings Account balance: $" + savingsAccount.Balance);

Console.WriteLine("Debiting $70 to Savings Account");
savingsAccount.Debit(70);
Console.WriteLine("Savings Account balance: $" + savingsAccount.Balance);

Console.WriteLine("Crediting $30 to Savings Account");
savingsAccount.Credit(30);
Console.WriteLine("Savings Account balance: $" + savingsAccount.Balance);

double interest = savingsAccount.CalculateInterest();
Console.WriteLine("Crediting $" + interest.ToString() + " in interest to Savings Account ");
savingsAccount.Credit(interest);
Console.WriteLine("Savings Account balance: $" + savingsAccount.Balance);

Console.WriteLine("\nChecking Account:");

CheckingAccount checkingAccount = new CheckingAccount(200, 1);
Console.WriteLine("\nChecking Account balance: $" +  checkingAccount.Balance);

Console.WriteLine("Debiting $150 to Checking Account");
Console.WriteLine("$1 transaction fee charged");
checkingAccount.Debit(150);
Console.WriteLine("Checking Account balance: $" + checkingAccount.Balance);

Console.WriteLine("Crediting $30 to Checking Account");
Console.WriteLine("$1 transaction fee charged");
checkingAccount.Credit(30);
Console.WriteLine("Checking Account balance: $" + checkingAccount.Balance);
