namespace AOC2026.Day04;

public sealed class Day04 : ISolution
{
    private const string pattern = "roygbv";

    /// <inheritdoc/>
    public static int DayNumber => 4;

    /// <inheritdoc/>
    public void SolveFirstPuzzle()
    {
        int instructions = 0;
        List<string> barcodes = ((ISolution)this).ReadPuzzleInput("Day04/input.txt").ToList();
        
        foreach (string barcode in barcodes)
        {
            instructions += EvaluateBarcode(barcode);
        }

        Console.WriteLine($"Instructions: {instructions}");
    }

    /// <inheritdoc/>
    public void SolveSecondPuzzle()
    {
        string barcode = string.Join("", ((ISolution)this).ReadPuzzleInput("Day04/input.txt").ToList());
        Console.WriteLine($"Instructions: {EvaluateBarcode(barcode)}");
    }

    private int EvaluateBarcode(string barcode)
    {
        foreach (int length in Enumerable.Range(1, barcode.Length))
        {
            if (EvaluateWindowLength(length, barcode))
            {
                return length;
            }
        }
        return barcode.Length;
    }

    private bool EvaluateWindowLength(int length, string barcode)
    {
        string window = string.Concat(Enumerable.Repeat("?", length));
        foreach ((int i, char character) in barcode.Index())
        {
            int positionInWindow = i % length;
            if (barcode[i] == '?')
            {
                continue;
            }
            if (window[positionInWindow] != '?' && window[positionInWindow] != barcode[i])
            {
                return false;
            }
            string prefix = positionInWindow == 0 ? "" : window[0..positionInWindow];
            string suffix = positionInWindow + 1 == length ? "" : window[(positionInWindow+1)..window.Length];
            window = prefix + barcode[i] + suffix;
            if (window.Length != length)
            {
                Console.WriteLine("You messed up");
            }
        }
        return true;
    }
}