using MyMonkeyApp.Helpers;
using System;


class Program
{
    static void Main(string[] args)
    {
        string input;
        do
        {
            Console.Clear();
            PrintMonkeyArt();
            Console.WriteLine("🐒 Monkey Console App 🐒");
            Console.WriteLine("1. List All Monkeys");
            Console.WriteLine("2. Get Monkey Details by Name");
            Console.WriteLine("3. Pick a Random Monkey");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");
            input = Console.ReadLine();

            Console.Clear();

            switch (input)
            {
                case "1":
                    foreach (var monkey in MonkeyHelper.GetMonkeys())
                        Console.WriteLine($"{monkey.Name} - {monkey.Location} - Pop: {monkey.Population}");
                    break;

                case "2":
                    Console.Write("Enter monkey name: ");
                    var name = Console.ReadLine();
                    var result = MonkeyHelper.GetMonkeyByName(name);
                    if (result != null)
                        Console.WriteLine($"{result.Name} - {result.Location} - Population: {result.Population}");
                    else
                        Console.WriteLine("Monkey not found.");
                    break;

                case "3":
                    var randomMonkey = MonkeyHelper.GetRandomMonkey();
                    PrintMonkeyArt();
                    Console.WriteLine($"Random Monkey: {randomMonkey.Name} from {randomMonkey.Location} with {randomMonkey.Population} population.");
                    break;
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();

        } while (input != "4");
    }

    static void PrintMonkeyArt()
    {
        Console.WriteLine(@"
   .-""-.
  / .-. \
 |  | |  |
 | (o o) |
 |  \_/  |
  \     /
   `---'
 (monkey)
");
    }
}