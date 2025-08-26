using MyMonkeyApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMonkeyApp.Helpers
{
    public static class MonkeyHelper
    {
        private static List<Monkey> monkeys = new List<Monkey>
        {
            new Monkey { Name = "Capuchin", Location = "South America", Population = 10000 },
            new Monkey { Name = "Howler", Location = "Central America", Population = 5000 },
            new Monkey { Name = "Macaque", Location = "Asia", Population = 8000 },
        };

        public static List<Monkey> GetMonkeys() => monkeys;

        public static Monkey? GetMonkeyByName(string name)
        {
            return monkeys.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static Monkey GetRandomMonkey()
        {
            Random rand = new Random();
            int index = rand.Next(monkeys.Count);
            return monkeys[index];
        }
    }
}
