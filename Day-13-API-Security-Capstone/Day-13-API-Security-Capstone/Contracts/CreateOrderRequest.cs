using System.ComponentModel.DataAnnotations;

namespace Day13.Contracts;

// Deliberately excludes CustomerId, Role, IsPaid, Total and UnitPrice.
// Identity and money are resolved server-side, never trusted from the body.
public sealed class CreateOrderRequest
{
    [Required, StringLength(40, MinimumLength = 3)]
    public string ProductCode { get; init; } = "";

    [Range(1, 20)]
    public int Quantity { get; init; }
}
