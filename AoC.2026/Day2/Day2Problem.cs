using System.Text;

namespace AoC._2026.Day2;

public class Day2Problem
{
    private readonly string _input;

    public Day2Problem()
    {
        _input = ReadInput();
    }
    
    public Day2Problem(string input)
    {
        _input = input;
    }
    
    public int Execute()
    {
        const string waypoints = "roygbv";

        var currentWaypointIndex = 0;
        var totalDistanceCovered = 0;

        foreach (var target in _input)
        {
            do
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                totalDistanceCovered++;
            } while (waypoints[currentWaypointIndex] != target);
        }

        return totalDistanceCovered;
    }

    public int ExecutePart2()
    {
        var instructionsCount = new Dictionary<char, int>();
        foreach (var instruction in _input)
        {
            var count = instructionsCount.GetValueOrDefault(instruction, 0);
            instructionsCount[instruction] = count + 1;
        }

        var sb = new StringBuilder(_input.Length);
        var rCount = instructionsCount.GetValueOrDefault('r', 0);
        var oCount = instructionsCount.GetValueOrDefault('o', 0);
        var yCount = instructionsCount.GetValueOrDefault('y', 0);
        var gCount = instructionsCount.GetValueOrDefault('g', 0);
        var bCount = instructionsCount.GetValueOrDefault('b', 0);
        var vCount = instructionsCount.GetValueOrDefault('v', 0);

        sb.Append('r', rCount);
        sb.Append('v', vCount);
        sb.Append('b', bCount);
        sb.Append('g', gCount);
        sb.Append('y', yCount);
        sb.Append('o', oCount);

        var newInstructions = sb.ToString();
        var result = new Day2Problem(newInstructions);
        return result.Execute();
    }
    
    private static string ReadInput()
    {
        return File.ReadAllText("Day2/input.txt");
    }
}