using AoC._2026.Day1;
using Shouldly;

namespace AoC;

public class Day1ProblemTests
{
    [Fact]
    public void Example()
    {
        var input = new List<int>
        {
            57,
            57,
            55,
            57,
            76,
            78,
            57,
            45,
            43,
            78,
            43,
            76,
            43,
            78,
            57,
            45,
            57,
            76,
            43,
            43,
            76,
        };
        var sut = new Day1Problem(input);
        var result = sut.Execute();
        const int expected = 186276;
        result.ShouldBe(expected);
    }
}