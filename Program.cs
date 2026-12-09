using System.Reflection;

namespace AOC2026;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine(
                """
                Expected usage: dotnet run [DAY] [PUZZLE]

                DAY: Advent of Code day you wish to run the solution for
                PUZZLE: 1 or 2, representing the individual puzzle within a certain day
                """);
            return 1;
        }

        if (!int.TryParse(args[0], out int day) || day is < 1 or > 12)
        {
            Console.WriteLine("Invalid day provided. Provide an integer between 1 and 12");
            return 1;
        }
        if (!int.TryParse(args[1], out int puzzle) || puzzle is < 1 or > 2)
        {
            Console.WriteLine("Invalid puzzle provided. Provide an integer between 1 and 2");
            return 1;
        }

        Type? implementation = Assembly.GetAssembly(typeof(ISolution))?.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && type.GetInterface(nameof(ISolution)) != null)
            .First(type => type.GetProperty(nameof(ISolution.DayNumber))?.GetValue(null) is int dayNumber && dayNumber == day);
        if (implementation == null)
        {
            Console.WriteLine($"No implementation has been provided for day {day}");
            return 1;
        }
        
        ISolution? solution = (ISolution?)Activator.CreateInstance(implementation);
        if (solution == null)
        {
            Console.WriteLine($"An invalid implementation has been provided for day {day}");
            return 1;
        }

        if (puzzle == 1)
        {
            solution.SolveFirstPuzzle();
        }
        else if (puzzle == 2)
        {
            solution.SolveSecondPuzzle();
        }
        return 0;
    }
}