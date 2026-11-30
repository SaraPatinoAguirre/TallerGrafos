namespace Backend;

// Indicates whether a stop is a pickup or a delivery.
public enum StopKind
{
    Pickup,
    Delivery
}

// Represents a single action at a location for a specific package.
public readonly record struct Stop(string Location, StopKind Kind, int PackageId);