using System.ComponentModel.DataAnnotations;

namespace Day13.Contracts;

public sealed class LoginRequest
{
    [Required, StringLength(80, MinimumLength = 3)]
    public string UserName { get; init; } = "";

    [Required, StringLength(200, MinimumLength = 12)]
    public string Password { get; init; } = "";
}
