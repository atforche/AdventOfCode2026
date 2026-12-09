namespace AOC2026.Day01;

public sealed class Day01 : ISolution
{
    /// <inheritdoc/>
    public static int DayNumber => 1;

    /// <inheritdoc/>
    public void SolveFirstPuzzle()
    {
        Dictionary<int, int> countsById = GetCountsById();
        List<int> topThree = countsById.OrderByDescending(pair => pair.Value).Select(pair => pair.Key).Take(3).ToList();
        Console.WriteLine($"Top 3: {string.Join(", ", topThree)}");
        Console.WriteLine($"Result: {topThree[0] * topThree[1] * topThree[2]}");
    }

    /// <inheritdoc/>
    public void SolveSecondPuzzle()
    {
        Dictionary<int, int> countsById = GetCountsById();
        List<int> topThree = countsById.OrderBy(pair => pair.Value).Select(pair => pair.Key).Take(3).ToList();
        Console.WriteLine($"Bottom 3: {string.Join(", ", topThree)}");
        Console.WriteLine($"Result: {topThree[0] * topThree[1] * topThree[2]}");
    }

    private Dictionary<int, int> GetCountsById()
    {
        List<int> ids = ((ISolution)this).ReadPuzzleInput("Day01/input.txt").Select(int.Parse).ToList();
        Dictionary<int, int> countsById = new();
        foreach (int id in ids)
        {
            if (countsById.ContainsKey(id))
            {
                countsById[id] += 1;
            }
            else
            {
                countsById.Add(id, 1);
            }
        }
        return countsById;
    }
}