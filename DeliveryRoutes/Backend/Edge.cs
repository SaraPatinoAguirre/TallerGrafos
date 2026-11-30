namespace Backend;

// Represents a directed edge with a destination vertex and weight in meters.
public class Edge
{
    public string To { get; set; }
    public double Weight { get; set; }

    public Edge(string to, double weight)
    {
        To = to;
        Weight = weight;
    }
}