using System.Text.RegularExpressions;

namespace AOC2026.Day05;

public sealed class Day05 : ISolution
{
    private const int maxLength = 3; 

    /// <inheritdoc/>
    public static int DayNumber => 5;

    /// <inheritdoc/>
    public void SolveFirstPuzzle()
    {
        List<Button> buttons = ((ISolution)this).ReadPuzzleInput("Day05/input.txt").Single().Split(" ").Select(Button.ParseButton).ToList();
        
        HashSet<int> reachedNumber = [];
        EvaluatePermutationsPartOne(buttons, [], 0, reachedNumber);
        Console.WriteLine($"Sum: {reachedNumber.Sum()}");
    }

    /// <inheritdoc/>
    public void SolveSecondPuzzle()
    {
        List<Button> buttons = ((ISolution)this).ReadPuzzleInput("Day05/input.txt").Single().Split(" ").Select(Button.ParseButton).ToList();
        
        HashSet<int> reachedNumber = [];
        EvaluatePermutationsPartTwo(buttons, [], 0, reachedNumber);
        Console.WriteLine($"Sum: {reachedNumber.Sum()}");
    }

    private void EvaluatePermutationsPartOne(List<Button> buttons, List<Button> currentPath, int currentValue, HashSet<int> reachedNumbers)
    {
        if (currentPath.Count == maxLength)
        {
            return;
        }
        foreach (Button button in buttons)
        {
            int newValue = button.Press(currentValue);
            reachedNumbers.Add(newValue);
            EvaluatePermutationsPartOne(buttons, currentPath.Append(button).ToList(), newValue, reachedNumbers);
        }
    }

    private void EvaluatePermutationsPartTwo(List<Button> buttons, List<Button> currentPath, int currentValue, HashSet<int> reachedNumbers)
    {
        foreach (Button button in buttons)
        {
            if (!button.IsValid(currentValue, reachedNumbers))
            {
                continue;
            }
            int newValue = button.Press(currentValue);
            reachedNumbers.Add(newValue);
            EvaluatePermutationsPartTwo(buttons, currentPath.Append(button).ToList(), newValue, reachedNumbers);
        }
    }

    #region Classes

    private abstract class Button
    {
        /// <summary>
        /// Performs the effect of pressing this button on the provided input string
        /// </summary>
        public abstract int Press(int input);

        /// <summary>
        /// Determines if this button is valid to press
        /// </summary>
        public bool IsValid(int input, HashSet<int> reachedNumbers)
        {
            int result = Press(input);
            if (result.ToString().Length > 4)
            {
                return false;
            }
            if (input == result || reachedNumbers.Contains(result))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Parses the buttons from the puzzles input into a Button instance
        /// </summary>
        public static Button ParseButton(string input)
        {
            if (input == "[bksp]")
            {
                return new BackspaceButton();
            }
            if (input == "[oct]")
            {
                return new OctalButton();
            }
            if (Regex.Match(input, @"^\[(\d+)\]$") is { Success: true } append)
            {
                return new AppendButton(int.Parse(append.Groups[1].Value));
            }
            if (Regex.Match(input, @"^\[\*(\d+)\]$") is { Success: true } multiply)
            {
                return new MultiplyButton(int.Parse(multiply.Groups[1].Value));
            }
            if (Regex.Match(input, @"^\[/(\d+)\]$") is { Success: true } divide)
            {
                return new DivideButton(int.Parse(divide.Groups[1].Value));
            }
            if (Regex.Match(input, @"^\[(\d)->(\d)\]$") is { Success: true } replace)
            {
                return new ReplaceButton(replace.Groups[1].Value[0], replace.Groups[2].Value[0]);
            }
            throw new ArgumentException($"Unrecognized button: {input}", nameof(input));
        }
    }

    private sealed class AppendButton(int digit) : Button
    {
        public override int Press(int input)
        {
            if (input == 0)
            {
                return digit;
            }
            return int.Parse(string.Concat(input, digit));
        }
    }

    private sealed class MultiplyButton(int digit) : Button
    {
        public override int Press(int input) => input * digit;
    }

    private sealed class DivideButton(int digit) : Button
    {
        public override int Press(int input) => input / digit;
    }

    private sealed class ReplaceButton(char originalDigit, char newDigit) : Button
    {
        public override int Press(int input) => int.Parse(input.ToString().Replace(originalDigit, newDigit));
    }

    private sealed class OctalButton() : Button
    {
        public override int Press(int input) => int.Parse(Convert.ToString(input, 8));
    }

    private sealed class BackspaceButton() : Button
    {
        public override int Press(int input)
        {
            string inputString = input.ToString();
            int inputLength = inputString.Length;
            if (inputLength == 1)
            {
                return 0;
            }
            return int.Parse(inputString[0..(inputLength - 1)]);
        }
    }

    #endregion
}