using AoC._2026.Day5;
using Shouldly;

namespace AoC;

public class Day5roblemTests
{
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    public void Examples(string input, int expectedResult)
    {
        var sut = new Day5Problem(input);
        var result = sut.Execute();
        result.ShouldBe(expectedResult);
    }
    
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public void ExamplesPart2(string input, int expectedResult)
    {
        var sut = new Day5Problem(input);
        var result = sut.ExecutePart2();
        result.ShouldBe(expectedResult);
    }
}