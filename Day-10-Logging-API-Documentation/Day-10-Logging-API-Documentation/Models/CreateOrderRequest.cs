using System.ComponentModel.DataAnnotations;

namespace Day10.LoggingApi.Models;

/// <summary>Request data for a new Addis Eats delivery order.</summary>
public sealed class CreateOrderRequest
{
    /// <summary>Customer display name. Example: Abebe Kebede.</summary>
    /// <example>Abebe Kebede</example>
    [Required, StringLength(80, MinimumLength = 2)]
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>Restaurant name. Example: Yod Abyssinia.</summary>
    /// <example>Yod Abyssinia</example>
    [Required, StringLength(100)]
    public string RestaurantName { get; init; } = string.Empty;

    /// <summary>Delivery area, not a full street address. Example: Bole, Addis Ababa.</summary>
    /// <example>Bole, Addis Ababa</example>
    [Required, StringLength(80)]
    public string DeliveryArea { get; init; } = string.Empty;

    /// <summary>Order subtotal in Ethiopian birr. Example: 850.00.</summary>
    /// <example>850.00</example>
    [Range(typeof(decimal), "1", "100000")]
    public decimal SubtotalEtb { get; init; }
}
