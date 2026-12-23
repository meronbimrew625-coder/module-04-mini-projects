using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Day12Authorization.Data;
using Day12Authorization.Models;
using Microsoft.IdentityModel.Tokens;

namespace Day12Authorization.Services;

public sealed class DemoTokenService(IConfiguration configuration)
{
    public string Create(string role)
    {
        var (id, email, restaurantId, permissions) = role switch
        {
            "CustomerA" => (DemoData.CustomerA, "customer.a@example.test", (Guid?)null, Array.Empty<string>()),
            "CustomerB" => (DemoData.CustomerB, "customer.b@example.test", (Guid?)null, Array.Empty<string>()),
            "RestaurantOwner" => (DemoData.OwnerA, "owner@example.test", (Guid?)DemoData.RestaurantA, new[] { "restaurant:manage" }),
            "Courier" => (DemoData.CourierA, "courier@example.test", (Guid?)null, Array.Empty<string>()),
            "Admin" => (DemoData.Admin, "admin@example.test", (Guid?)null, new[] { "restaurant:manage" }),
            _ => throw new ArgumentException("Unknown demo account.")
        };
        var actualRole = role.StartsWith("Customer", StringComparison.Ordinal) ? "Customer" : role;
        var claims = new List<Claim>
        {
            new("sub", id.ToString()),
            new("jti", Guid.NewGuid().ToString()),
            new("name", "Demo User"),
            new("role", actualRole),
            new("email", email)
        };
        if (restaurantId is not null) claims.Add(new Claim("restaurant_id", restaurantId.Value.ToString()));
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SigningKey"]!));
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
