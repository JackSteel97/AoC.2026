
using System.Text;

namespace AoC._2026.Day4;

public class Day4Problem
{
    private readonly List<string> _input;

    public Day4Problem()
    {
        _input = ReadInput();
    }

    public Day4Problem(string input)
    {
        _input = input.Split(Environment.NewLine).ToList();
    }

    public int Execute()
    {
        var totalInstructions = 0;
        foreach (var barcode in _input)
        {
            totalInstructions += InstructionsToCreateBarcode(barcode);
        }

        return totalInstructions;
    }
    

    public int ExecutePart2()
    {
        var bigBarcode = string.Join("", _input);
        return InstructionsToCreateBarcode(bigBarcode);
    }

    public int InstructionsToCreateBarcode(string barcode)
    {
        if (barcode.All(x => x == '?'))
        {
            return 1;
        }
        
        for (var sequenceLength = 1; sequenceLength <= barcode.Length; sequenceLength++)
        {
            var sequenceAttempt = barcode.Substring(0, sequenceLength);
            var sequenceWithBlanksReplaced = ReplaceBlanks(barcode, sequenceAttempt);
            if (CheckIfInstructionsAreValid(barcode, sequenceWithBlanksReplaced))
            {
                return sequenceAttempt.Length;
            }
        }

        return -1;
    }

    private bool CheckIfInstructionsAreValid(string barcode, string instructions)
    {
        for (var i = 0; i < barcode.Length; i++)
        {
            var barcodeChar =  barcode[i];
            var instructionIndex = i % instructions.Length;
            var instructionChar = instructions[instructionIndex];

            if (instructionChar != barcodeChar && barcodeChar != '?')
            {
                return false;
            }
        }

        return true;
    }

    private string ReplaceBlanks(string barcode, string sequenceAttempt)
    {
        var newSequence = new StringBuilder();
        
        for (var i = 0; i < sequenceAttempt.Length; i++)
        {
            var sequenceChar = sequenceAttempt[i];
            if (sequenceChar == '?')
            {
                // find the next iteration that isn't '?'
                var sequenceOffsetIteration = 0;
                char barcodeChar = '?';
                do
                {
                    sequenceOffsetIteration++;
                    var barcodeIndex = (sequenceAttempt.Length *sequenceOffsetIteration) + i;
                    if (barcodeIndex >= barcode.Length)
                    {
                        break; // There aren't any
                    }
                    barcodeChar = barcode[barcodeIndex];
                } while (barcodeChar == '?');
                newSequence.Append(barcodeChar);
            }
            else
            {
                newSequence.Append(sequenceChar);
                
            }
        }
        return newSequence.ToString();
    }

    private static List<string> ReadInput()
    {
        return File.ReadAllLines("Day4/input.txt").ToList();
    }
}