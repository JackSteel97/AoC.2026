using AoC._2026.Day1;
using AoC._2026.Day2;
using AoC._2026.Day3;
using AoC._2026.Day4;
using AoC._2026.Day5;
using AoC._2026.Day6;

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
        
        Console.WriteLine("======================= Day 4 =======================");
        Console.WriteLine(new Day4Problem().Execute());
        Console.WriteLine(new Day4Problem().ExecutePart2());
        Console.WriteLine("=====================================================");
        
        Console.WriteLine("======================= Day 5 =======================");
        Console.WriteLine(new Day5Problem().Execute());
        Console.WriteLine(new Day5Problem().ExecutePart2());
        Console.WriteLine("=====================================================");
        
        Console.WriteLine("======================= Day 6 =======================");
        Console.WriteLine(new Day6Problem().Execute());
       //Console.WriteLine(new Day6Problem().ExecutePart2());
        Console.WriteLine("=====================================================");
    }
}