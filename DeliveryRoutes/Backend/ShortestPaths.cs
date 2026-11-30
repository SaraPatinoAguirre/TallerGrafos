namespace Backend;

// Computes shortest distances and paths using Dijkstra's algorithm.
public class ShortestPaths
{
    private readonly Graph<string> _graph;
    private readonly Dictionary<string, Dictionary<string, double>> _distances = new();
    private readonly Dictionary<string, Dictionary<string, string?>> _previous = new();

    public ShortestPaths(Graph<string> graph, IEnumerable<string> sources)
    {
        _graph = graph;

        foreach (string source in sources.Distinct())
        {
            if (_graph.HasVertex(source))
            {
                RunDijkstra(source);
            }
        }
    }

    private void RunDijkstra(string source)
    {
        var dist = new Dictionary<string, double>();
        var prev = new Dictionary<string, string?>();
        var pq = new PriorityQueue<string, double>();

        foreach (string vertex in _graph.Vertices)
        {
            dist[vertex] = double.PositiveInfinity;
            prev[vertex] = null;
        }

        dist[source] = 0;
        pq.Enqueue(source, 0);

        while (pq.Count > 0)
        {
            pq.TryDequeue(out string? current, out double currentDist);
            if (current == null || currentDist > dist[current])
            {
                continue;
            }

            foreach (var (next, weight) in _graph.GetNeighbors(current))
            {
                double newDist = currentDist + weight;
                if (newDist < dist[next])
                {
                    dist[next] = newDist;
                    prev[next] = current;
                    pq.Enqueue(next, newDist);
                }
            }
        }

        _distances[source] = dist;
        _previous[source] = prev;
    }

    public double Distance(string from, string to)
    {
        if (from == to)
        {
            return 0;
        }

        if (_distances.TryGetValue(from, out var map) && map.TryGetValue(to, out double d))
        {
            return d;
        }

        return double.PositiveInfinity;
    }

    public List<string> Path(string from, string to)
    {
        var result = new List<string>();
        if (from == to)
        {
            result.Add(from);
            return result;
        }

        if (!_previous.TryGetValue(from, out var prevMap))
        {
            return result;
        }

        string? current = to;
        while (current != null)
        {
            result.Add(current);
            if (current == from)
            {
                break;
            }
            prevMap.TryGetValue(current, out current);
        }

        if (result.Count == 0 || result[^1] != from)
        {
            return new List<string>();
        }

        result.Reverse();
        return result;
    }
}