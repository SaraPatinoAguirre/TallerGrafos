namespace Backend;

// Prints the planned route step by step in a readable format.
public static class RoutePrinter
{
    public static void Print(
        string start,
        int packageCount,
        int locationCount,
        int streetCount,
        int oneWayCount,
        List<Stop> route,
        RoutePlanner planner)
    {
        Console.WriteLine($"Posicion inicial: {start}");
        Console.WriteLine($"Paquetes: {packageCount} Ubicaciones: {locationCount} Calles: {streetCount} ({oneWayCount} de un solo sentido)");

        // Group consecutive stops at the same location.
        var stopsByPlace = new List<List<Stop>>();
        foreach (var stop in route)
        {
            if (stopsByPlace.Count > 0 && stopsByPlace[^1][0].Location == stop.Location)
            {
                stopsByPlace[^1].Add(stop);
            }
            else
            {
                stopsByPlace.Add(new List<Stop> { stop });
            }
        }

        string currentLocation = start;
        int stopIndex = 1;

        foreach (var group in stopsByPlace)
        {
            string nextLocation = group[0].Location;
            double meters = planner.SegmentDistance(currentLocation, nextLocation);

            var deliveries = group
                .Where(s => s.Kind == StopKind.Delivery)
                .Select(s => s.PackageId)
                .OrderBy(id => id)
                .ToList();

            var pickups = group
                .Where(s => s.Kind == StopKind.Pickup)
                .Select(s => s.PackageId)
                .OrderBy(id => id)
                .ToList();

            string actionSummary = BuildActionSummary(deliveries, pickups);

            if (currentLocation == nextLocation && stopIndex == 1)
            {
                Console.WriteLine($"{stopIndex}. En {nextLocation}: {actionSummary}.");
            }
            else
            {
                Console.WriteLine($"{stopIndex}. Ir de {currentLocation} a {nextLocation} ({meters:0} m): {actionSummary}.");
                List<string> path = planner.PathBetween(currentLocation, nextLocation);
                if (path.Count > 0)
                {
                    Console.WriteLine($"Camino: {string.Join(" -> ", path)}");
                }
            }

            currentLocation = nextLocation;
            stopIndex++;
        }

        double totalKm = planner.TotalDistance(route) / 1000.0;
        Console.WriteLine("Todos los paquetes fueron recogidos y entregados.");
        Console.WriteLine($"Recorrido total: {totalKm:0.00} km");
    }

    private static string BuildActionSummary(List<int> deliveries, List<int> pickups)
    {
        var actions = new List<string>();

        // Print deliveries first, then pickups.
        if (deliveries.Count > 0)
        {
            actions.Add(deliveries.Count == 1
                ? $"entregar paquete {deliveries[0]}"
                : $"entregar paquetes {JoinNumbers(deliveries)}");
        }

        if (pickups.Count > 0)
        {
            actions.Add(pickups.Count == 1
                ? $"recoger paquete {pickups[0]}"
                : $"recoger paquetes {JoinNumbers(pickups)}");
        }

        return string.Join(" y ", actions);
    }

    private static string JoinNumbers(List<int> numbers)
    {
        if (numbers.Count == 1)
        {
            return numbers[0].ToString();
        }
        if (numbers.Count == 2)
        {
            return $"{numbers[0]} y {numbers[1]}";
        }

        return $"{string.Join(", ", numbers.Take(numbers.Count - 1))} y {numbers[^1]}";
    }
}