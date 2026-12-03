using AoC._2026.Day3;
using Shouldly;

namespace AoC;

public class Day3ProblemTests
{
    [Theory]
    [InlineData(@"#...#
.....
.....
.....
#...#", 1)]
    [InlineData(@".#..#
.....
.....
.#..#
.....", 1)]
    [InlineData(@".....
.....
.##..
.##..
.....", 1)]
    [InlineData(@"#.###
.##.#
##.##
.#.#.
.##.#", 1)]
    [InlineData(@"#..#
.##.
.##.
#..#", 2)]
    [InlineData(@"#...#
.....
..#.#
.....
#.#.#", 2)]
    [InlineData(@"#...#..
.......
..#...#
.......
#...#..
.......
..#...#", 2)]
    [InlineData(@".##..
.##.#
.....
#.##.
..##.", 2)]
    [InlineData(@"#.#.#
.....
#.#.#
.....
#.#.#", 5)]
    [InlineData(@"#####
#####
#####
#####
#####", 30)]
    public void Examples(string input, int expectedResult)
    {
        var sut = new Day3Problem(input);
        var result = sut.Execute();
        result.ShouldBe(expectedResult);
    }
    
    [Theory]
    [InlineData(@"#...#
.....
.....
.....
#...#", 1)]
    [InlineData(@".#...
....#
.....
#....
...#.", 1)]
    [InlineData(@"..#..
.....
#...#
.....
..#..", 1)]
    [InlineData(@"....#..
.......
#......
.......
......#
.......
..#....", 1)]
    [InlineData(@"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#", 6)]
    [InlineData(@"..#....
....#..
.#....#
...#...
#....#.
..#....
....#..", 6)]
    [InlineData(@"#.###
.##.#
##.##
.#.#.
.##.#", 5)]
    [InlineData(@"#######
#######
#######
#######
#######
#######
#######", 196)]
    public void ExamplesPart2(string input, int expectedResult)
    {
        var sut = new Day3Problem(input);
        var result = sut.ExecutePart2();
        result.ShouldBe(expectedResult);
    }
    
}