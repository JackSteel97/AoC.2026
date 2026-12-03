using System.Text;
using AoC._2026.Day2;

namespace AoC._2026.Day3;

public class Day3Problem
{
    private readonly string _input;

    public Day3Problem()
    {
        _input = ReadInput();
    }

    public Day3Problem(string input)
    {
        _input = input;
    }

    public int Execute()
    {
        var map = SplitInput(_input);
        var mapHeight = map.Length;
        var mapWidth = map[0].Length;

        var squaresFound = 0;
        for (var y = 0; y < mapHeight - 1; y++)
        {
            for (var x = 0; x < mapWidth - 1; x++)
            {
                squaresFound += CheckForSquaresAt(x, y, mapHeight, mapWidth, ref map);
            }
        }

        return squaresFound;
    }
    
    private int CheckForSquaresAtWithRotation(int x, int y, int mapHeight, int mapWidth, ref char[][] map)
    {
        var distanceToEdgeX = mapWidth - x;
        var distanceToEdgeY = mapHeight - y;
        var biggestAvailableSquare = Math.Min(distanceToEdgeX, distanceToEdgeY);

        var squareFoundCount = 0;
        for (var squareEdgeLength = 1; squareEdgeLength < biggestAvailableSquare; squareEdgeLength++)
        {
            var topY = y;
            var bottomY = y + squareEdgeLength;
            var leftX = x;
            var rightX = x + squareEdgeLength;

            var maxRotation = squareEdgeLength - 1;
            var rotationAmount = 0;
            do
            {
                var topLeft = map[topY][leftX + rotationAmount];
                var topRight = map[topY + rotationAmount][rightX];
                var bottomLeft = map[bottomY - rotationAmount][leftX];
                var bottomRight = map[bottomY][rightX - rotationAmount];

                if (topLeft == '#' &&
                    topRight == '#' &&
                    bottomLeft == '#' &&
                    bottomRight == '#')
                {
                    squareFoundCount++;
                }

                rotationAmount++;
            } while (rotationAmount <= maxRotation);
        }

        return squareFoundCount;
    }

    private int CheckForSquaresAt(int x, int y, int mapHeight, int mapWidth, ref char[][] map)
    {
        var distanceToEdgeX = mapWidth - x;
        var distanceToEdgeY = mapHeight - y;
        var biggestAvailableSquare = Math.Min(distanceToEdgeX, distanceToEdgeY);

        var squareFoundCount = 0;
        for (var squareEdgeLength = 1; squareEdgeLength < biggestAvailableSquare; squareEdgeLength++)
        {
            var topY = y;
            var bottomY = y + squareEdgeLength;
            var leftX = x;
            var rightX = x + squareEdgeLength;
            
            var topLeft = map[topY][leftX];
            var topRight = map[topY][rightX];
            var bottomLeft = map[bottomY][leftX];
            var bottomRight = map[bottomY][rightX];

            if (topLeft == '#' &&
                topRight == '#' &&
                bottomLeft == '#' &&
                bottomRight == '#')
            {
                squareFoundCount++;
            }
        }

        return squareFoundCount;
    }

    public int ExecutePart2()
    {
        var map = SplitInput(_input);
        var mapHeight = map.Length;
        var mapWidth = map[0].Length;

        var squaresFound = 0;
        for (var y = 0; y < mapHeight - 1; y++)
        {
            for (var x = 0; x < mapWidth - 1; x++)
            {
                squaresFound += CheckForSquaresAtWithRotation(x, y, mapHeight, mapWidth, ref map);
            }
        }

        return squaresFound;
    }

    private static char[][] SplitInput(string input)
    {
        var lines = input.Split(Environment.NewLine);
        return lines.Select(x => x.ToCharArray()).ToArray();
    }

    private static string ReadInput()
    {
        return File.ReadAllText("Day3/input.txt");
    }
}