// Console.WriteLine("Bob's Big Giveaway");
// Console.Write("Choose a door: 1, 2, or 3: ");
// string userValue = Console.ReadLine();

// if (userValue == "1")
// {
//     Console.WriteLine("You won a new car!");
// }
// else if (userValue == "2")
// {
//     Console.WriteLine("You won a new boat!");
// }
// else if (userValue == "3")
// {
//     Console.WriteLine("You won a new cat!");
// }
// else
// {
//     Console.WriteLine("Sorry, we didn't understand. You lose!");
// }


Console.WriteLine("Bob's Big Giveaway");
Console.Write("Choose a door: 1, 2, or 3: ");
string userValue = Console.ReadLine();

string message = (userValue == "1") ? "boat" : "strand of lint";
Console.WriteLine($"You won a {message}!");
