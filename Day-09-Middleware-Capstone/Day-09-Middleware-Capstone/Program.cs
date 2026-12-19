using Day09MiddlewareCapstone.Filters;
using Day09MiddlewareCapstone.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuditActionFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<RequestTimingOptions>(
    builder.Configuration.GetSection("RequestTiming"));
builder.Services.AddSingleton<AuditActionFilter>();

var app = builder.Build();

// 1. Exception handling must be first so it can catch failures downstream.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Establish the correlation ID before downstream middleware can fail.
app.UseMiddleware<CorrelationIdMiddleware>();

// 3. Time the request after correlation has been established.
app.UseMiddleware<RequestTimingMiddleware>();

// 4. Development-only API documentation.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 5. Redirect HTTP to HTTPS.
app.UseHttpsRedirection();

// 6. Routing selects the endpoint before endpoint-specific branches.
app.UseRouting();

// 7. Demonstrate short-circuiting only for the /api/secure branch.
//    A missing/invalid key returns 401 and the controller is never invoked.
app.Map("/api/secure", secureBranch =>
{
    secureBranch.UseMiddleware<ApiKeyMiddleware>();
    secureBranch.UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();
    });
});

// 8. Public controller endpoints.
app.MapControllers();

// FUTURE COMPONENTS — keep these in the documented canonical positions.
// app.UseRateLimiter();       // After routing; before authentication/authorization.
// app.UseAuthentication();    // After routing; before authorization.
// app.UseAuthorization();     // After authentication; before endpoint execution.

app.Run();
