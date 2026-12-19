using System.Text.Json;
using System.Text.Json.Serialization;
using Day08.ValidationErrorHandling.Infrastructure;
using Day08.ValidationErrorHandling.Middleware;
using Day08.ValidationErrorHandling.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IRestaurantService, RestaurantService>();
builder.Services.AddSingleton<IOrderService, OrderService>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers(options => options.Filters.Add<ValidationProblemFilter>())
    .ConfigureApiBehaviorOptions(options => options.SuppressModelStateInvalidFilter = true)
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Must be first: catches exceptions from all downstream middleware and endpoints.
app.UseMiddleware<ProblemDetailsExceptionMiddleware>();
app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();

public partial class Program { }
