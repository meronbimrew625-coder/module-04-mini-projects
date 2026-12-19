namespace Day07.RestApiDesign.Models;

public sealed record Restaurant(
    int Id,
    string Name,
    string Area,
    decimal DeliveryFeeEtb,
    bool IsOpen);
