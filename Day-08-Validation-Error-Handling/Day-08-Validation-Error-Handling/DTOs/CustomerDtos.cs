using System.ComponentModel.DataAnnotations;
using Day08.ValidationErrorHandling.Validation;

namespace Day08.ValidationErrorHandling.DTOs;

public sealed record RegisterCustomerRequest
{
    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 80 characters.")]
    public string Name { get; init; } = "";

    [Required(ErrorMessage = "Mobile number is required.")]
    [EthiopianMobile]
    public string MobileNumber { get; init; } = "";
}

public sealed record CustomerDto(int Id, string Name, string MobileNumber);
