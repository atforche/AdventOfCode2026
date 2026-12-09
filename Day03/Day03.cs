namespace AOC2026.Day03;

public sealed class Day03 : ISolution
{
    /// <inheritdoc/>
    public static int DayNumber => 3;

    /// <inheritdoc/>
    public void SolveFirstPuzzle()
    {
        int squares = 0;

        List<List<char>> grid = ((ISolution)this).ReadPuzzleInput("Day03/input.txt").Select(row => row.ToList()).ToList();
        foreach (int x in Enumerable.Range(0, grid.Count))
        {
            foreach (int y in Enumerable.Range(0, grid[0].Count))
            {
                foreach (int sideLength in Enumerable.Range(1, Math.Max(grid.Count, grid[0].Count)))
                {
                    if (EvaluateSquare(grid, x, y, sideLength, 0))
                    {
                        squares++;
                    }
                }
            }
        }

        Console.WriteLine($"Total Squares: {squares}");
    }

    /// <inheritdoc/>
    public void SolveSecondPuzzle()
    {
        int squares = 0;

        List<List<char>> grid = ((ISolution)this).ReadPuzzleInput("Day03/input.txt").Select(row => row.ToList()).ToList();
        foreach (int x in Enumerable.Range(0, grid.Count))
        {
            foreach (int y in Enumerable.Range(0, grid[0].Count))
            {
                foreach (int sideLength in Enumerable.Range(1, Math.Max(grid.Count, grid[0].Count)))
                {
                    foreach (int firstLeg in Enumerable.Range(1, sideLength))
                    {
                        int secondLeg = sideLength - firstLeg;
                        if (EvaluateSquare(grid, x, y, firstLeg, secondLeg))
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Total Squares: {squares}");
    }

    private static bool EvaluateSquare(List<List<char>> grid, int x, int y, int firstLeg, int secondLeg)
    {
        var topLeft = new Point(x, y);
        if (!topLeft.IsValidCorner(grid))
        {
            return false;
        }
        var topRight = new Point(x + firstLeg, y + secondLeg);
        if (!topRight.IsValidCorner(grid))
        {
            return false;
        }
        var bottomRight = new Point(topRight.x - secondLeg, topRight.y + firstLeg);
        if (!bottomRight.IsValidCorner(grid))
        {
            return false;
        }
        var bottomLeft = new Point(bottomRight.x - firstLeg, bottomRight.y - secondLeg);
        if (!bottomLeft.IsValidCorner(grid))
        {
            return false;
        }
        return true;
    }

    private record Point(int x, int y)
    {
        public bool IsValidCorner(List<List<char>> grid)
        {
            if (x < 0 || x + 1 > grid.Count)
            {
                return false;
            }
            if (y < 0 || y + 1 > grid[0].Count)
            {
                return false;
            }
            if (grid[x][y] == '.')
            {
                return false;
            }
            return true;
        }
    };
}