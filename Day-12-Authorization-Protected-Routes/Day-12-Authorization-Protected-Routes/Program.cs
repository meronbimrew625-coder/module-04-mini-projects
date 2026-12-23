using System.Security.Claims;
using System.Text;
using Day12Authorization.Authorization;
using Day12Authorization.Data;
using Day12Authorization.Models;
using Day12Authorization.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwt = builder.Configuration.GetSection("Jwt");
var key = jwt["SigningKey"] ?? throw new InvalidOperationException("Jwt:SigningKey is missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Every endpoint requires authentication unless explicitly marked [AllowAnonymous].
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // Example of a named policy combining a role and a claim.
    options.AddPolicy("RestaurantManager", policy =>
        policy.RequireRole("RestaurantOwner", "Admin")
              .RequireClaim("permission", "restaurant:manage"));
});

builder.Services.AddSingleton<DemoData>();
builder.Services.AddSingleton<OrderAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationHandler>(sp => sp.GetRequiredService<OrderAuthorizationHandler>());
builder.Services.AddSingleton<DemoTokenService>();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
