using MathGame.Models;

namespace MathGame
{
    internal class Engine
    {
        internal void AdditionGame(string message)
        {
            var random = new Random();
            int first, second, score = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                Console.WriteLine(message);

                first = random.Next(1, 9);
                second = random.Next(1, 9);

                Console.WriteLine($"{first} + {second}");
                var result = Console.ReadLine();
                result = Helpers.ValidateResult(result);
           

                if (int.Parse(result) == first + second)
                {
                    score++;
                    Console.WriteLine("Your answer was correct!");
                }
                else
                {
                    Console.WriteLine("Your answer was incorrect.");
                }

                if (i < 4)
                {
                    Console.WriteLine("Press any key for the next question");
                }
                else
                {
                    Console.WriteLine($"Game over. Your final score is: {score}. Press any key to return to the menu.");
                }

                Console.ReadLine();
            }

            Helpers.AddToHistory(score, GameType.Additon);
        }

        internal void SubrtactionGame(string message)
        {
            var random = new Random();
            int first, second, score = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                Console.WriteLine(message);

                first = random.Next(1, 9);
                second = random.Next(1, 9);

                Console.WriteLine($"{first} - {second}");
                var result = Console.ReadLine();
                result = Helpers.ValidateResult(result);

                if (int.Parse(result) == first - second)
                {
                    score++;
                    Console.WriteLine("Your answer was correct!");
                }
                else
                {
                    Console.WriteLine("Your answer was incorrect.");
                }

                if (i < 4)
                {
                    Console.WriteLine("Press any key for the next question");
                }
                else
                {
                    Console.WriteLine($"Game over. Your final score is: {score}. Press any key to return to the menu.");
                }

                Console.ReadLine();
            }

            Helpers.AddToHistory(score, GameType.Subtraction);
        }

        internal void MultiplicationGame(string message)
        {
            var random = new Random();
            int first, second, score = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                Console.WriteLine(message);

                first = random.Next(1, 9);
                second = random.Next(1, 9);

                Console.WriteLine($"{first} * {second}");
                var result = Console.ReadLine();
                result = Helpers.ValidateResult(result);

                if (int.Parse(result) == first * second)
                {
                    score++;
                    Console.WriteLine("Your answer was correct!");
                }
                else
                {
                    Console.WriteLine("Your answer was incorrect.");
                }

                if (i < 4)
                {
                    Console.WriteLine("Press any key for the next question");
                }
                else
                {
                    Console.WriteLine($"Game over. Your final score is: {score}. Press any key to return to the menu.");
                }

                Console.ReadLine();
            }

            Helpers.AddToHistory(score, GameType.Multiplication);
        }

        internal void DivisionGame(string message)
        {
            var random = new Random();
            int first, second, score = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                Console.WriteLine(message);

                var numbers = Helpers.GetDivisionNumbers();

                first = numbers[0];
                second = numbers[1];

                Console.WriteLine($"{first} / {second}");
                var result = Console.ReadLine();
                result = Helpers.ValidateResult(result);

                if (int.Parse(result) == first / second)
                {
                    score++;
                    Console.WriteLine("Your answer was correct!");
                }
                else
                {
                    Console.WriteLine("Your answer was incorrect.");
                }

                if (i < 4)
                {
                    Console.WriteLine("Press any key for the next question");
                }
                else
                {
                    Console.WriteLine($"Game over. Your final score is: {score}. Press any key to return to the menu.");
                }

                Console.ReadLine();
            }

            Helpers.AddToHistory(score, GameType.Division);
        }

        int[] GetDivisionNumbers()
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
