namespace Day57RestApiDesign.Models;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled
}

public sealed class Order
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public required string CustomerName { get; set; }
    public List<string> Items { get; set; } = [];
    public decimal TotalEtb { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
