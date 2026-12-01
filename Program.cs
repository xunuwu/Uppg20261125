namespace Uppg20261125;

internal class Program
{
    static void Main(string[] args)
    {
        var assignments = (Action[])[five_one, five_two, five_three, five_four, five_five, five_six, five_seven, five_eight, five_nine, five_ten, five_eleven, five_twelve];

        Console.WriteLine("välj uppgift 5.{nr}");
        Console.Write("ange nr: ");

        // not catching errors here :p
        int num = int.Parse(Console.ReadLine()!);
        assignments[num - 1]();
    }

    static void five_one()
    {
        string[] meningar = ["hej på dig", "hallå kompis", "lite testmeningar här!"];
        for (int i = 0; i < meningar.Length; i++)
        {
            if (i != 0)
               Console.WriteLine();
            Console.WriteLine(meningar[i]);
        }
    }

    static void five_two()
    {
        Console.Write("Hur många heltal vill du skriva in? ");

        if (!int.TryParse(Console.ReadLine()!, out int count))
        {
            Console.WriteLine("Felaktig input");
            return;
        }

        Console.WriteLine($"Skriv in {count} heltal");

        var numbers = new int[count];

        for (int i = 0; i < count; i++)
        {
            if (!int.TryParse(Console.ReadLine()!, out int num))
            {
                Console.WriteLine("Felaktig input");
                return;
            }

            numbers[i] = num;
        }

        Console.WriteLine($"Här är talen du skrev in:");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Tal {i + 1}: {numbers[i]}");
        }
    }

    static void five_three()
    {
        string[] questions =
        [
            "vad är 1+1?",
            "vad är sveriges huvudstad?",
            "vilken är första bokstaven i Nicklas?",
            "hur många myror är fler än fyra elefanter?",
        ];
        string[] answers = ["2", "stockholm", "n", "5"];

        Console.Write("Vilken fråga vill du försöka svara på? (1-4) ");

        if (!int.TryParse(Console.ReadLine()!, out int choiceNumber))
        {
            Console.WriteLine("Input måste vara ett giltigt tal");
            return;
        }
        else if (choiceNumber > 4 || choiceNumber < 1)
        {
            Console.WriteLine("Frågenumret måste vara mellan 1 och 4");
            return;
        }

        int index = choiceNumber - 1;
        Console.Write($"{questions[index]} ");

        string userAnswer = Console.ReadLine()!.ToLower();

        if (userAnswer == answers[index])
        {
            Console.WriteLine("Rätt svar!");
        }
        else
        {
            Console.WriteLine("Fel svar");
        }
    }

    static void five_four()
    {
        // (its lowkey a mess)
        {
            string[] names = ["Christopher", "Abrahama", "Abraham", "Juliet", "Björn", "Petter"];

            string firstAlphabeticName = names[0];

            for (int i = 1; i < names.Length; i++)
            {
                string name = names[i];
                int nameLength = name.Length;
                int firstLength = firstAlphabeticName.Length;

                for (int x = 0; x < firstLength && x < nameLength; x++)
                {
                    if (name[x] > firstAlphabeticName[x])
                    {
                        goto outer; // to continue the outer loop, no loop labels until C#15 :(
                    }
                }

                // prefer shorter names if otherwise equal. Ann should always come before Anna
                if (nameLength < firstLength)
                    firstAlphabeticName = name;

                outer:
                ;
            }

            Console.WriteLine(firstAlphabeticName);
        }

        // another more concise version that doesnt use a for-loop
        // {
        //     string[] names = ["Christopher", "Abraham", "Abrahama", "Juliet", "Björn", "Petter"];
        //     Console.WriteLine(names.Order().First());
        // }
    }

    static void five_five()
    {
        string[] outputs =
        [
            "möjligtvis",
            "garanterat",
            "aldrid",
            "troligtvis",
            "absolut",
            "nog inte",
            "tror det",
            "osäkert",
            "helt säkert",
            "omöjligt",
        ];

        var rand = new Random();

        while (true)
        {
            if (Console.ReadLine() == "a")
            {
                break;
            }

            Console.WriteLine(outputs[rand.Next() % outputs.Length]);
        }
    }

    static void five_six()
    {
        // orkar inte hantera felaktig input. struntar i det :)

        long result = Console.ReadLine()!.Split('*').Select(long.Parse).Aggregate((a, b) => a * b);
        Console.WriteLine(result);
    }

    static void five_seven()
    {
        string[] countries = [.. ((string[])["Kina", "Indien", "USA", "Indonesien", "Pakistan"]).Select((x, i) => $"{i + 1}. {x}")];
        foreach (string s in countries)
        {
            Console.WriteLine(s);
        }

        Console.Write($"Ange de nummer du vill visa: (1-{countries.Length}) ");

        foreach (var n in Console.ReadLine()!.Split(' ').Select(int.Parse).Select(x => --x).Where(x => x < countries.Length && x >= 0))
        {
            Console.WriteLine(countries[n]);
        }
    }

    static void five_eight()
    {
        int[] numbers = [123, 6819, 18250, 126, 76];

        foreach (int num in numbers)
        {
            foreach (char digit in num.ToString())
            {
                Console.Write(digit);
                Thread.Sleep(250);
            }
            Console.WriteLine();
            Thread.Sleep(500);
        }
    }

    static void five_nine()
    {
        var names = new List<string>();
        for (int i = 0; i < 1_000; i++)
        {
            Console.Write("Vill du ange ett till namn? (ja/nej) ");
            if (Console.ReadLine() == "nej")
                break;
            Console.Write("skriv namnet: ");
            names.Add(Console.ReadLine()!);
        }

        Console.WriteLine("vad för namn vill du veta antalet gånger det förekommer i listan?");
        string name = Console.ReadLine()!;
        Console.WriteLine(names.Count(n => n == name));
    }

    static void five_ten()
    {
        int[] numbers = [1, 2, 2, 2, 3, 3, 3, 5, 4, 8, 9, 2, 3, 4, 4, 4, 5, 5, 5];

        var sorted = numbers.CountBy(x => x).OrderByDescending(x => x.Value);
        var max = sorted.DefaultIfEmpty().Max(x => x.Value);
        var resultStrings = sorted.Where(x => x.Value == max).Select(x => x.Key.ToString());
        var seperators = resultStrings.Select((_, n) => n == 1 ? " och " : ", ").Reverse();
        var output = string.Join("", resultStrings.Zip(seperators).SelectMany<(string, string), string>(x => [x.Item1, x.Item2]).SkipLast(1));

        Console.WriteLine($"Följande tal är vanligast: {output}");
    }

    static void five_eleven()
    {
        int?[][] testCases =
        [
            [1, 4, 7, 10, 2],
            [12345, 45561, 15451, 64132423, 4524],
            [61, 51414, -1321, 312345, 61123, -56223, 5601],
        ];

        // istället för att sortera och sedan ta den i mitten så ersätter jag
        // det högsta och det lägsta talet i varje iteration med null fram till
        // att det högsta och lägsta talet är samma
        foreach (var input in testCases)
        {
            while (true)
            {
                (int Num, int Pos) min = (int.MaxValue, -1);
                (int Num, int Pos) max = (int.MinValue, -1);

                for (int i = 0; i < input.Length; i++)
                {
                    int? num = input[i];
                    if (num == null)
                        continue;

                    if (num < min.Num)
                    {
                        min = ((int)num, i);
                    }
                    if (num > max.Num)
                    {
                        max = ((int)num, i);
                    }
                }

                if (max.Num == min.Num)
                {
                    Console.WriteLine(max.Num);
                    break;
                }

                input[max.Pos] = null;
                input[min.Pos] = null;
            }
        }
    }

    static void five_twelve()
    {
        int die_count = 5;
        int die_sides = 6;

        var rand = new Random();
        (int Number, bool Locked)[] dice = new (int, bool)[die_count];

        while (true)
        {
            for (int i = 0; i < dice.Length; i++)
            {
                if (!dice[i].Locked)
                {
                    dice[i].Number = rand.Next(1, die_sides + 1);
                }
            }

            for (int i = 0; i < dice.Length; i++)
            {
                Console.WriteLine($"tärning nr. {i + 1}: {dice[i].Number} {(dice[i].Locked ? "(låst)" : "")}");
            }


            if (dice.All(x => x.Locked))
               break;

            Console.WriteLine("Vilka tärningar vill du låsa in? Ange en serie nummer med mellanslag mellan");

            var locks = Console
                .ReadLine()!
                .Split(' ')
                .SelectMany<string, int>(x => int.TryParse(x, out int res) ? [res] : [])
                .Where(x => x > 0 && x <= die_count);

            foreach (int lockNumber in locks)
            {
                dice[lockNumber - 1].Locked = true;
            }
        }
    }
}
