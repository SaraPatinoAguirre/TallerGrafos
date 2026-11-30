using System.Globalization;

namespace Backend;

// Loads and validates city streets from a plain text file.
public static class CityFile
{
    public static Graph<string> Load(string path, out int streetCount, out int oneWayCount)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"City file not found: {path}");
        }

        var graph = new Graph<string>(directed: true);
        var seenStreets = new HashSet<string>();
        string[] lines = File.ReadAllLines(path);

        streetCount = 0;
        oneWayCount = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            string line = lines[i].Trim();

            // Skip blank lines and comment lines.
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            string[] parts = line.Split(',');
            if (parts.Length != 4)
            {
                throw new FormatException($"Line {lineNumber}: expected 4 fields separated by commas.");
            }

            string from = parts[0].Trim();
            string to = parts[1].Trim();
            string distanceText = parts[2].Trim();
            string direction = parts[3].Trim().ToLowerInvariant();

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                throw new FormatException($"Line {lineNumber}: street endpoints cannot be empty.");
            }

            if (!double.TryParse(distanceText, NumberStyles.Any, CultureInfo.InvariantCulture, out double distance) || distance <= 0)
            {
                throw new FormatException($"Line {lineNumber}: distance must be a positive number.");
            }

            if (direction != "twoway" && direction != "oneway")
            {
                throw new FormatException($"Line {lineNumber}: invalid direction '{parts[3].Trim()}'.");
            }

            // Normalize pair order so (A, B) and (B, A) are detected as the same street.
            string a = string.CompareOrdinal(from, to) <= 0 ? from : to;
            string b = string.CompareOrdinal(from, to) <= 0 ? to : from;
            string streetKey = $"{a}--{b}";

            if (!seenStreets.Add(streetKey))
            {
                throw new InvalidOperationException($"Line {lineNumber}: duplicate street between {from} and {to}.");
            }

            streetCount++;

            if (direction == "twoway")
            {
                graph.AddEdge(from, to, distance);
                graph.AddEdge(to, from, distance);
            }
            else
            {
                oneWayCount++;
                graph.AddEdge(from, to, distance);
            }
        }

        return graph;
    }
}