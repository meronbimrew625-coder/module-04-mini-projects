namespace AddisEats.Api.Models;

public sealed class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    // Currency values use decimal, never double.
    public decimal Price { get; set; }
}
