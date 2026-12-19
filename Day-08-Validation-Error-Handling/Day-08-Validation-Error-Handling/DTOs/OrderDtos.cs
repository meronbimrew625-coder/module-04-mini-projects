using System.ComponentModel.DataAnnotations;
using Day08.ValidationErrorHandling.Models;

namespace Day08.ValidationErrorHandling.DTOs;

public sealed record CreateOrderRequest : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "RestaurantId must be a positive integer.")]
    public int RestaurantId { get; init; }

    [Required(ErrorMessage = "At least one order line is required.")]
    [MinLength(1, ErrorMessage = "An order must contain at least one line.")]
    public List<CreateOrderLineRequest> Lines { get; init; } = [];

    [Required(ErrorMessage = "Customer mobile number is required.")]
    [Day08.ValidationErrorHandling.Validation.EthiopianMobile]
    public string CustomerMobileNumber { get; init; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Lines.Count > 20)
            yield return new ValidationResult("An order cannot contain more than 20 lines.", [nameof(Lines)]);
    }
}

public sealed record CreateOrderLineRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a positive integer.")]
    public int ProductId { get; init; }

    [Range(1, 20, ErrorMessage = "Quantity must be between 1 and 20.")]
    public int Quantity { get; init; }
}

public sealed record UpdateOrderStatusRequest
{
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Status must be pending, accepted, preparing, delivered, or cancelled.")]
    public OrderStatus? Status { get; init; }
}

public sealed record OrderDto(int Id, int RestaurantId, decimal TotalEtb, OrderStatus Status, DateTime CreatedAtUtc);
