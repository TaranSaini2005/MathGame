using MathGame.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame
{
    internal class Helpers
    {
        internal static List<Game> games = new();

        internal static void AddToHistory(int score, GameType type)
        {
            games.Add(new Game { Score = score, Date = DateTime.Now, Type = type});
        }

        internal static void GetGames()
        {
            Console.Clear();
            Console.WriteLine("Game History");
            Console.WriteLine("----------------------------------------");

            if (games.Count > 0)
            {
                foreach (Game game in games)
                {
                    Console.WriteLine($"{game.Date} - {game.Type}: {game.Score}pts");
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

        internal static string? ValidateResult(string result)
        {
            while (string.IsNullOrEmpty(result) || !Int32.TryParse(result, out _))
            {
                Console.WriteLine("Your answer need to be an integer. Try again.");
                result = Console.ReadLine();
            }

            return result;
        }

        internal static string? GetName()
        {
            Console.WriteLine("Please type your name");
            var name = Console.ReadLine();

            while(string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Name can't be empty");
                name = Console.ReadLine();
            }

            return name;
        }
    }
}