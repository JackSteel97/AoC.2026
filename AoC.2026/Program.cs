using AoC._2026.Day1;
using AoC._2026.Day2;
using AoC._2026.Day3;

namespace AoC._2026;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("======================= Day 1 =======================");
        Console.WriteLine(new Day1Problem().Execute());
        Console.WriteLine(new Day1Problem().ExecutePart2());
        Console.WriteLine("=====================================================");
        
        Console.WriteLine("======================= Day 2 =======================");
        Console.WriteLine(new Day2Problem().Execute());
        Console.WriteLine(new Day2Problem().ExecutePart2());
        Console.WriteLine("=====================================================");
        
        Console.WriteLine("======================= Day 3 =======================");
        Console.WriteLine(new Day3Problem().Execute());
        Console.WriteLine(new Day3Problem().ExecutePart2());
        Console.WriteLine("=====================================================");
    }
}