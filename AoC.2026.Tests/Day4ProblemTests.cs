using AoC._2026.Day4;
using Shouldly;

namespace AoC;

public class Day4roblemTests
{
    [Theory]
    [InlineData(@"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???", 16)]
    public void Examples(string input, int expectedResult)
    {
        var sut = new Day4Problem(input);
        var result = sut.Execute();
        result.ShouldBe(expectedResult);
    }
    
    [Theory]
    [InlineData(@"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r", 16)]
    public void Part2Examples(string input, int expectedResult)
    {
        var sut = new Day4Problem(input);
        var result = sut.ExecutePart2();
        result.ShouldBe(expectedResult);
    }
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void ExamplesOneByOne(string input, int expectedResult)
    {
        var sut = new Day4Problem(input);
        var result = sut.InstructionsToCreateBarcode(input);
        result.ShouldBe(expectedResult);
    }
}