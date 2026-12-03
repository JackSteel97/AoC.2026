namespace AoC._2026.Day1;

public class Day1Problem
{
    private readonly List<int> _input;

    public Day1Problem()
    {
        _input = ReadInput();
    }
    
    public Day1Problem(List<int> input)
    {
        _input = input;
    }
    
    public int Execute()
    {
        var frequencyCount = new Dictionary<int, int>();
        foreach (var item in _input)
        {
            var count = frequencyCount.GetValueOrDefault(item, 0);
            frequencyCount[item] = count + 1;
        }

        var top3 = frequencyCount.OrderByDescending(x => x.Value).Take(3).Select(x=>x.Key).ToArray();
        return top3[0] * top3[1] * top3[2];
    }
    
    public int ExecutePart2()
    {
        var frequencyCount = new Dictionary<int, int>();
        foreach (var item in _input)
        {
            var count = frequencyCount.GetValueOrDefault(item, 0);
            frequencyCount[item] = count + 1;
        }

        var top3 = frequencyCount.OrderBy(x => x.Value).Take(3).Select(x=>x.Key).ToArray();
        return top3[0] * top3[1] * top3[2];
    }
    
    private static List<int> ReadInput()
    {
        var lines = File.ReadAllLines("Day1/input.txt");
        return lines.Select(l => int.Parse(l)).ToList();
    }
}