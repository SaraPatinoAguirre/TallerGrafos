namespace Backend;

// Directed weighted graph implemented with an adjacency list.
public class Graph<T> where T : notnull
{
    private readonly Dictionary<T, List<(T To, double Weight)>> _adjacency = new();
    private readonly bool _directed;

    public Graph(bool directed = true)
    {
        _directed = directed;
    }

    public IEnumerable<T> Vertices => _adjacency.Keys;

    public void AddVertex(T vertex)
    {
        if (!_adjacency.ContainsKey(vertex))
        {
            _adjacency[vertex] = new List<(T, double)>();
        }
    }

    public bool HasVertex(T vertex)
    {
        return _adjacency.ContainsKey(vertex);
    }

    public void AddEdge(T from, T to, double weight)
    {
        AddVertex(from);
        AddVertex(to);

        _adjacency[from].Add((to, weight));

        if (!_directed)
        {
            _adjacency[to].Add((from, weight));
        }
    }

    public IReadOnlyList<(T To, double Weight)> GetNeighbors(T vertex)
    {
        if (_adjacency.TryGetValue(vertex, out var neighbors))
        {
            return neighbors;
        }

        return Array.Empty<(T, double)>();
    }
}