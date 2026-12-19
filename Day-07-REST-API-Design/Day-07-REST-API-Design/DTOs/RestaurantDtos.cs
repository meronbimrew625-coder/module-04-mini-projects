namespace Day07.RestApiDesign.DTOs;

public sealed record RestaurantDto(
    int Id,
    string Name,
    string Area,
    decimal DeliveryFeeEtb,
    bool IsOpen);

public sealed record RestaurantQuery
{
    public string? Area { get; init; }
    public List<string>? Areas { get; init; }
    public decimal? MaxFeeEtb { get; init; }
    public int Page { get; init; } = 1;
    public int Limit { get; init; } = 10;
}
