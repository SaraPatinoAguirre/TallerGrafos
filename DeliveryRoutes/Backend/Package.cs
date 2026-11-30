namespace Backend;

// Stores a package id and its pickup and delivery locations.
public readonly record struct Package(int Id, string Pickup, string Delivery);