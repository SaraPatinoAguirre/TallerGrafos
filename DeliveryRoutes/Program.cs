using Backend;

// Reads command-line arguments or asks for input interactively.
string cityPath;
string packagesPath;
string startLocation;

if (args.Length >= 3)
{
    cityPath = args[0].Trim();
    packagesPath = args[1].Trim();
    startLocation = args[2].Trim();
}
else
{
    Console.Write("City file path: ");
    cityPath = (Console.ReadLine() ?? "").Trim();

    Console.Write("Packages file path: ");
    packagesPath = (Console.ReadLine() ?? "").Trim();

    Console.Write("Start location: ");
    startLocation = (Console.ReadLine() ?? "").Trim();
}

try
{
    Graph<string> city = CityFile.Load(cityPath, out int streetCount, out int oneWayCount);
    List<Package> packages = PackageFile.Load(packagesPath, city);

    var planner = new RoutePlanner(city, packages, startLocation);
    List<Stop> route = planner.Plan();

    if (!planner.IsValid(route))
    {
        Console.WriteLine("Error: generated route is invalid.");
        return;
    }

    int locationCount = city.Vertices.Count();
    RoutePrinter.Print(startLocation, packages.Count, locationCount, streetCount, oneWayCount, route, planner);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}