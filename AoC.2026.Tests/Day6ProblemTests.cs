using AoC._2026.Day6;
using Shouldly;

namespace AoC;

public class Day6roblemTests
{
    [Theory]
    [InlineData(@"7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3", 6)]
    public void Example(string input, int expectedResult)
    {
        var sut = new Day6Problem(input);
        var result = sut.Execute();
        result.ShouldBe(expectedResult);
    }
}