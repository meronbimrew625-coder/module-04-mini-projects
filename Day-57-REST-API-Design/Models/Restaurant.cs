namespace Day57RestApiDesign.Models;

public sealed class Restaurant
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Area { get; init; }
    public decimal DeliveryFeeEtb { get; init; }
}
