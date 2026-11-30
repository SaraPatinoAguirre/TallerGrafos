namespace Backend;

// Loads and validates pickup and delivery tasks from a plain text file.
public static class PackageFile
{
    public static List<Package> Load(string path, Graph<string> city)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Packages file not found: {path}");
        }

        string[] lines = File.ReadAllLines(path);
        var pickups = new Dictionary<int, string>();
        var deliveries = new Dictionary<int, string>();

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
            if (parts.Length != 3)
            {
                throw new FormatException($"Line {lineNumber}: expected 3 fields separated by commas.");
            }

            string location = parts[0].Trim();
            string action = parts[1].Trim().ToLowerInvariant();
            string idText = parts[2].Trim();

            if (!city.HasVertex(location))
            {
                throw new InvalidOperationException($"Line {lineNumber}: location '{location}' does not exist in city map.");
            }

            if (action != "pickup" && action != "delivery")
            {
                throw new FormatException($"Line {lineNumber}: action must be Pickup or Delivery.");
            }

            if (!int.TryParse(idText, out int packageId) || packageId <= 0)
            {
                throw new FormatException($"Line {lineNumber}: package id must be an integer greater than 0.");
            }

            if (action == "pickup")
            {
                if (pickups.ContainsKey(packageId))
                {
                    throw new InvalidOperationException($"Line {lineNumber}: duplicate Pickup for package {packageId}.");
                }
                pickups[packageId] = location;
            }
            else
            {
                if (deliveries.ContainsKey(packageId))
                {
                    throw new InvalidOperationException($"Line {lineNumber}: duplicate Delivery for package {packageId}.");
                }
                deliveries[packageId] = location;
            }
        }

        var allPackageIds = new HashSet<int>(pickups.Keys);
        allPackageIds.UnionWith(deliveries.Keys);

        var packages = new List<Package>();
        foreach (int id in allPackageIds.OrderBy(x => x))
        {
            if (!pickups.TryGetValue(id, out string? pickupLoc))
            {
                throw new InvalidOperationException($"Package {id} is missing a Pickup task.");
            }
            if (!deliveries.TryGetValue(id, out string? deliveryLoc))
            {
                throw new InvalidOperationException($"Package {id} is missing a Delivery task.");
            }

            packages.Add(new Package(id, pickupLoc, deliveryLoc));
        }

        return packages;
    }
}