namespace Backend;

// Builds and improves a valid pickup-and-delivery route.
public class RoutePlanner
{
    private readonly Graph<string> _city;
    private readonly IReadOnlyList<Package> _packages;
    private readonly string _start;
    private readonly ShortestPaths _paths;

    public RoutePlanner(Graph<string> city, IReadOnlyList<Package> packages, string start)
    {
        _city = city;
        _packages = packages;
        _start = start;

        if (!_city.HasVertex(_start))
        {
            throw new ArgumentException($"Start location '{_start}' does not exist in the city map.");
        }

        var keyLocations = new HashSet<string> { _start };
        foreach (var pkg in _packages)
        {
            keyLocations.Add(pkg.Pickup);
            keyLocations.Add(pkg.Delivery);
        }

        _paths = new ShortestPaths(_city, keyLocations);
        ValidateReachability(keyLocations);
    }

    private void ValidateReachability(HashSet<string> locations)
    {
        foreach (string loc in locations)
        {
            if (loc != _start && double.IsPositiveInfinity(_paths.Distance(_start, loc)))
            {
                throw new InvalidOperationException($"Location '{loc}' is not reachable from start '{_start}'.");
            }
        }

        foreach (string from in locations)
        {
            foreach (string to in locations)
            {
                if (from != to && double.IsPositiveInfinity(_paths.Distance(from, to)))
                {
                    throw new InvalidOperationException($"Cannot reach '{to}' from '{from}'.");
                }
            }
        }
    }

    public List<Stop> Plan()
    {
        if (_packages.Count == 0)
        {
            return new List<Stop>();
        }

        List<Stop> bestRoute = BuildGreedyRoute();
        double bestDistance = TotalDistance(bestRoute);

        // Try relocating each package under multiple fixed random seeds.
        int[] seeds = { 10, 25, 42, 99, 2026 };
        foreach (int seed in seeds)
        {
            var rng = new Random(seed);
            bool improved = true;

            while (improved)
            {
                improved = false;
                var orderedPackages = _packages.OrderBy(_ => rng.Next()).ToList();

                foreach (var pkg in orderedPackages)
                {
                    var pickup = new Stop(pkg.Pickup, StopKind.Pickup, pkg.Id);
                    var delivery = new Stop(pkg.Delivery, StopKind.Delivery, pkg.Id);

                    var baseList = bestRoute.Where(s => s.PackageId != pkg.Id).ToList();

                    for (int pPos = 0; pPos <= baseList.Count; pPos++)
                    {
                        for (int dPos = pPos + 1; dPos <= baseList.Count + 1; dPos++)
                        {
                            var candidate = new List<Stop>(baseList);
                            candidate.Insert(pPos, pickup);
                            candidate.Insert(dPos, delivery);

                            if (!IsValid(candidate))
                            {
                                continue;
                            }

                            double dist = TotalDistance(candidate);
                            if (dist + 1e-6 < bestDistance)
                            {
                                bestDistance = dist;
                                bestRoute = candidate;
                                improved = true;
                            }
                        }
                    }
                }
            }
        }

        return bestRoute;
    }

   private List<Stop> BuildGreedyRoute()
    {
        var route = new List<Stop>();
        var pickedUp = new HashSet<int>();
        var delivered = new HashSet<int>();
        string current = _start;
        int totalStops = _packages.Count * 2;

        while (route.Count < totalStops)
        {
            Stop? nextStop = null;
            double bestScore = double.NegativeInfinity;

            foreach (var pkg in _packages)
            {
                if (!pickedUp.Contains(pkg.Id))
                {
                    // Prioritize pickups whose locations are farther from the start point.
                    double distFromCurrent = _paths.Distance(current, pkg.Pickup);
                    double distFromStart = _paths.Distance(_start, pkg.Pickup);
                    double score = distFromStart - (distFromCurrent * 0.5);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        nextStop = new Stop(pkg.Pickup, StopKind.Pickup, pkg.Id);
                    }
                }
                else if (!delivered.Contains(pkg.Id))
                {
                    // Prioritize deliveries farther from start so the last deliveries stay closer to start.
                    double distFromCurrent = _paths.Distance(current, pkg.Delivery);
                    double distFromStart = _paths.Distance(_start, pkg.Delivery);
                    double score = distFromStart - (distFromCurrent * 0.5);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        nextStop = new Stop(pkg.Delivery, StopKind.Delivery, pkg.Id);
                    }
                }
            }

            if (nextStop == null)
            {
                throw new InvalidOperationException("No valid next stop found.");
            }

            route.Add(nextStop.Value);
            current = nextStop.Value.Location;

            if (nextStop.Value.Kind == StopKind.Pickup)
            {
                pickedUp.Add(nextStop.Value.PackageId);
            }
            else
            {
                delivered.Add(nextStop.Value.PackageId);
            }
        }

        return route;
    }
    
    public double SegmentDistance(string from, string to)
    {
        return _paths.Distance(from, to);
    }

    public double TotalDistance(List<Stop> route)
    {
        double total = 0;
        string current = _start;

        foreach (var stop in route)
        {
            total += _paths.Distance(current, stop.Location);
            current = stop.Location;
        }

        return total;
    }

    public bool IsValid(List<Stop> route)
    {
        if (route.Count != _packages.Count * 2)
        {
            return false;
        }

        var pickedUp = new HashSet<int>();
        var delivered = new HashSet<int>();

        foreach (var stop in route)
        {
            if (stop.Kind == StopKind.Pickup)
            {
                if (!pickedUp.Add(stop.PackageId))
                {
                    return false;
                }
            }
            else
            {
                if (!pickedUp.Contains(stop.PackageId) || !delivered.Add(stop.PackageId))
                {
                    return false;
                }
            }
        }

        return pickedUp.Count == _packages.Count && delivered.Count == _packages.Count;
    }

    public List<string> PathBetween(string from, string to)
    {
        return _paths.Path(from, to);
    }
}