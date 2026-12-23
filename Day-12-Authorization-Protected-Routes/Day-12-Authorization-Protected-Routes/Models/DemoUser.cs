namespace Day12Authorization.Models;

public sealed record DemoUser(Guid Id, string Email, string Role, Guid? RestaurantId, string[] Permissions);
