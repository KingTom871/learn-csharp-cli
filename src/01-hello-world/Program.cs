/*
 * Hello World
 * 12/18/2026 
 * 
 * https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/hello-world
 * https://learn.microsoft.com/en-us/dotnet/api/system.datetime.now?view=net-11.0
 */

string Greeting = "Hello World!";
string FirstName = "Ehsan";
string LastName = "Malik";

void SayHello()
{
    DateTime currentDate = DateTime.Now;

    Console.WriteLine($"Now: {currentDate}");
    Console.WriteLine($"{Greeting}, Greeting from {FirstName + LastName}.");
}

SayHello();