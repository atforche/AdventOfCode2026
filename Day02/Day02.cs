namespace AOC2026.Day02;

public sealed class Day02 : ISolution
{
    private const string pattern = "roygbv";

    /// <inheritdoc/>
    public static int DayNumber => 2;

    /// <inheritdoc/>
    public void SolveFirstPuzzle()
    {
        int currentDistance = 0;
        string program = ((ISolution)this).ReadPuzzleInput("Day02/input.txt").First();
        
        char currentPosition = 'r';
        foreach (char nextPosition in program)
        {
            currentDistance += CalculateDistance(currentPosition, nextPosition);
            currentPosition = nextPosition;
        }
        Console.WriteLine($"Total Distance: {currentDistance}");
    }

    /// <inheritdoc/>
    public void SolveSecondPuzzle()
    {
        Dictionary<char, int> countByWaypoint = new();
        string program = ((ISolution)this).ReadPuzzleInput("Day02/input.txt").First();

        foreach (char waypoint in program)
        {
            if (countByWaypoint.ContainsKey(waypoint))
            {
                countByWaypoint[waypoint]++;
            }
            else
            {
                countByWaypoint.Add(waypoint, 1);
            }
        }

        int currentDistance = 0;
        char currentPosition = 'r';
        string newProgram = "";
        while (countByWaypoint.Values.Any(value => value > 0))
        {
            char nextMove = GetNextMove(currentPosition, countByWaypoint);
            currentDistance += CalculateDistance(currentPosition, nextMove);
            currentPosition = nextMove;
            countByWaypoint[nextMove]--;
            newProgram = string.Join("", newProgram, nextMove);
        }

        Console.WriteLine($"Total Distance: {currentDistance}");
        Console.WriteLine($"New Program: {newProgram}");
    }

    private int CalculateDistance(char current, char destination)
    {
        int currentPosition = pattern.IndexOf(current);
        int destinationPosition = pattern.IndexOf(destination);

        if (currentPosition < destinationPosition)
        {
            return destinationPosition - currentPosition;
        }
        return pattern.Length - currentPosition + destinationPosition;
    }

    private IEnumerable<char> GetPrioritizedNextMoves(char current)
    {
        int currentPosition = pattern.IndexOf(current);
        string earlierMoves = string.Concat(pattern[0..(currentPosition+1)].Reverse());
        string laterMoves = currentPosition != pattern.Length ? string.Concat(pattern[(currentPosition+1)..pattern.Length].Reverse()) : "";
        return string.Concat(earlierMoves, laterMoves);
    }

    private char GetNextMove(char current, Dictionary<char, int> countByWaypoint)
    {
        foreach (char nextMove in GetPrioritizedNextMoves(current))
        {
            if (countByWaypoint.ContainsKey(nextMove) && countByWaypoint[nextMove] > 0)
            {
                return nextMove;
            }
        }
        throw new Exception("Unable to determine next move");
    }
}