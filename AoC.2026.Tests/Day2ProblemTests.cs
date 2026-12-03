using AoC._2026.Day2;
using Shouldly;

namespace AoC;

public class Day2ProblemTests
{
    [Theory]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    [InlineData("obbvb", 16)]
    public void Examples(string input, int expectedResult)
    {
        var sut = new Day2Problem(input);
        var result = sut.Execute();
        result.ShouldBe(expectedResult);
    }
    
    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Part2Examples(string input, int expectedResult)
    {
        var sut = new Day2Problem(input);
        var result = sut.ExecutePart2();
        result.ShouldBe(expectedResult);
    }
}