using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame
{
    internal class Menu
    {
        Engine engine = new();

        internal void ShowMenu(string? name, DateTime date)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Hello {name}.It's {date}. This is your math's game.\n");
            Console.WriteLine("Press any key to show menu");
            Console.ReadLine();
            Console.WriteLine("\n");

            bool isGameOn = true;

            do
            {
                Console.WriteLine($@"What game would you like to play today? choose from the options below:
                H - History
                A - Addition
                S - Subrtaction
                M - Multiplication
                D - Division 
                Q - Quit the program");
                Console.WriteLine("----------------------------------------");

                var selection = Console.ReadLine();
                selection = selection?.Trim().ToLower(); // Remove any whitespace and covert to lower case.

                switch (selection)
                {
                    case "a":
                        engine.AdditionGame("Addition game");
                        break;
                    case "s":
                        engine.SubrtactionGame("Subrtaction game");
                        break;
                    case "m":
                        engine.MultiplicationGame("Multiplication game");
                        break;
                    case "d":
                        engine.DivisionGame("Division game");
                        break;
                    case "h":
                        Helpers.GetGames();
                        break;
                    case "q":
                        Console.WriteLine("Goodbye");
                        isGameOn = false;
                        break;
                    default:
                        Console.WriteLine("Invalid input");
                        break;
                }

                Console.Clear();
            }
            while (isGameOn);
        }
    }
}