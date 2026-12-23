namespace Day12Authorization.Models;

public sealed class Order
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public Guid RestaurantId { get; init; }
    public Guid CourierId { get; set; }
    public string Status { get; set; } = "Placed";
    public decimal TotalEtb { get; init; }
}
