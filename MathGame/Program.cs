using MathGame;

// TUTORIAL: 17/31

var menu = new Menu();
var date = DateTime.UtcNow;
List<string> games = new();
string? name = GetName();

menu.ShowMenu(name, date);

string? GetName()
{
    Console.WriteLine("Please type your name");
    var name = Console.ReadLine();
    return name;
}

void Menu(string? name)
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Hello {name}.It's {date}. This is your math's game. That's great that you're working on improving yourself\n");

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
                AdditionGame("Addition game");
                break;
            case "s":
                SubrtactionGame("Subrtaction game");
                break;
            case "m":
                MultiplicationGame("Multiplication game");
                break;
            case "d":
                DivisionGame("Division game");
                break;
            case "h":
                GetGames();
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

void AdditionGame(string message)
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

    AddToHistory(score, "Addition");
}

void SubrtactionGame(string message)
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

    AddToHistory(score, "Subrtaction");
}

void MultiplicationGame(string message)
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

    AddToHistory(score, "Multiplication");
}

void DivisionGame(string message)
{
    var random = new Random();
    int first, second, score = 0;

    for (int i = 0; i < 5; i++)
    {
        Console.Clear();
        Console.WriteLine(message);

        var numbers = GetDivisionNumbers();

        first = numbers[0];
        second = numbers[1];

        Console.WriteLine($"{first} / {second}");
        var result = Console.ReadLine();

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

    AddToHistory(score, "Division");
}

void AddToHistory(int score, string type)
{
    games.Add($"{DateTime.Now} - {type}: Score = {score} ");
}

void GetGames()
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