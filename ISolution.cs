namespace AOC2026;

/// <summary>
/// Interface representing a solution to an AOC puzzle
/// </summary>
public interface ISolution
{
    /// <summary>
    /// Advent of Code day that this solution class applies to
    /// </summary>
    static abstract int DayNumber { get; }

    /// <summary>
    /// Solves the first puzzle associated with this day
    /// </summary>
    void SolveFirstPuzzle();

    /// <summary>
    /// Solves the secont puzzle associated with this day
    /// </summary>
    void SolveSecondPuzzle();

    /// <summary>
    /// Reads the lines from the provided input file
    /// </summary>
    /// <returns></returns>
    IEnumerable<string> ReadPuzzleInput(string filePath)
    {
        string basePath = "/home/atfor/AOC2026";
        return File.ReadAllLines(Path.Combine(basePath, filePath));
    } 
}