using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame
{
    internal class Helpers
    {
        static List<string> games = new();

        internal static void AddToHistory(int score, string type)
        {
            games.Add($"{DateTime.Now} - {type}: Score = {score} ");
        }

        internal static void GetGames()
        {
            Console.Clear();
            Console.WriteLine("Game History");
            Console.WriteLine("----------------------------------------");

            if (games.Count > 0)
            {
                foreach (string game in games)
                {
                    Console.WriteLine(game);
                }
            }
            else
            {
                Console.WriteLine("No games found");
            }

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\n");
            Console.WriteLine("Press any key to return to the menu.");
            Console.ReadLine();
        }

        internal static int[] GetDivisionNumbers()
        {
            var random = new Random();
            var first = random.Next(1, 99);
            var second = random.Next(1, 99);

            while (first % second != 0)
            {
                first = random.Next(1, 99);
                second = random.Next(1, 99);
            }

            var result = new int[2];
            result[0] = first;
            result[1] = second;
            return result;
        }
    }
}
