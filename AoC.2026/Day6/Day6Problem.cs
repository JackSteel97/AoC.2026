using System.Text;

namespace AoC._2026.Day6;

public class Day6Problem
{
    private readonly string _input;

    public Day6Problem()
    {
        _input = ReadInput();
    }

    public Day6Problem(string input)
    {
        _input = input;
    }
    

    public int Execute()
    {
        var grid = new LightGrid();
        var lines = _input.Split(Environment.NewLine);
        foreach (var line in lines)
        {
            var parts =  line.Split('-');
            var lightId = int.Parse(parts[0]);
            var connectedToLights = parts[1].Split(",").Select(int.Parse);
            grid.Add(lightId, connectedToLights);
        }

        var center = FindCenterOfGrid(grid);

        return center;
    }

    private int FindCenterOfGrid(LightGrid grid)
    {
        var corners = FindCorners(grid);
        var largestDistanceFromCorner = GetLargestCornerDistance(corners, grid);

        var leastWorstDistanceToCorners = largestDistanceFromCorner.MinBy(x => x.Value).Key;
        return leastWorstDistanceToCorners;
    }

    private  Dictionary<int, int> GetLargestCornerDistance(List<int> corners, LightGrid grid)
    {
        var connections = grid.GetAllLightConnections();
        var largestDistanceFromCorner = connections.Keys.ToDictionary(x => x, y => 0);
        foreach (var corner in corners)
        {
            var distanceFromCornerByLightId = Bfs(grid.GetAllLightConnections(), corner);
            foreach (var distanceEntry in distanceFromCornerByLightId)
            {
                var lightId = distanceEntry.Key;
                var distance = distanceEntry.Value;
                if (distance > largestDistanceFromCorner[lightId])
                {
                    largestDistanceFromCorner[lightId] = distance;
                }
            }
        }

        return largestDistanceFromCorner;
    }

    private List<int> FindCorners(LightGrid grid)
    {
        var connections = grid.GetAllLightConnections();
        var corners = new List<int>();
        foreach (var connection in connections)
        {
            var connectionCount = connection.Value.Count;
            if (connectionCount == 2)
            {
                corners.Add(connection.Key);
            }
        }

        if (corners.Count != 4)
        {
            throw new Exception("Not enough corners");
        }

        return corners;
    }
    
    static Dictionary<int, int> Bfs(Dictionary<int, HashSet<int>> graph, int start)
    {
        var dist = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var v))
        {
            foreach (var next in graph[v])
            {
                if (dist.TryAdd(next, dist[v] +1))
                {
                    queue.Enqueue(next);
                }
            }
        }
        return dist;
    }


    private static string ReadInput()
    {
        return File.ReadAllText("Day6/input.txt");
    }
}

public class LightGrid
{
    private readonly Dictionary<int, HashSet<int>> _allLightConnections;
    public LightGrid()
    {
        _allLightConnections = new Dictionary<int, HashSet<int>>();
    }

    public void Add(int lightId, IEnumerable<int> connectedTo)
    {
        foreach (var connection in connectedTo)
        {
            AddConnection(lightId, connection);
        }
    }

    private void AddConnection(int lightIdA, int lightIdB)
    {
        if (!_allLightConnections.TryGetValue(lightIdA, out var lightAConnections))
        {
            _allLightConnections.Add(lightIdA, new HashSet<int>(){lightIdB});
        }
        else
        {
            lightAConnections.Add(lightIdB);
        }

        if (!_allLightConnections.TryGetValue(lightIdB, out var lightBConnections))
        {
            _allLightConnections.Add(lightIdB, new HashSet<int>(){lightIdA});
        }
        else
        {
            lightBConnections.Add(lightIdA);
        }
    }

    public Dictionary<int, HashSet<int>> GetAllLightConnections()
    {
        return _allLightConnections;
    }
}