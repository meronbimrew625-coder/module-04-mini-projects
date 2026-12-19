using System.ComponentModel.DataAnnotations;
using Day08.ValidationErrorHandling.Validation;

namespace Day08.ValidationErrorHandling.DTOs;

public sealed record RestaurantDto(int Id, string Name, string Area, decimal DeliveryFeeEtb);

public sealed record CreateRestaurantRequest : IValidatableObject
{
    [Required(ErrorMessage = "Restaurant name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Restaurant name must be between 2 and 80 characters.")]
    public string Name { get; init; } = "";

    [Required(ErrorMessage = "Area is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Area must be between 2 and 50 characters.")]
    public string Area { get; init; } = "";

    [EtbAmount(0, 5000, ErrorMessage = "Delivery fee must be from 0 to 5,000 ETB.")]
    public decimal DeliveryFeeEtb { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name.Trim().Length < 2)
            yield return new ValidationResult("Restaurant name must contain at least two non-space characters.", [nameof(Name)]);
    }
}
