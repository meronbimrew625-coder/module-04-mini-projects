using Day14FileUploads.Authorization;
using Day14FileUploads.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Day 14 File Uploads API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory,
        $"{typeof(Program).Assembly.GetName().Name}.xml"), includeControllerXmlComments: true);
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 5 * 1024 * 1024;
});

builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddSingleton<IAuthorizationHandler, UploadResourceHandler>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("MenuPhotoWrite", policy => policy.Requirements.Add(
        new UploadResourceRequirement(UploadResourceAction.WriteMenuPhoto)));
    options.AddPolicy("DeliveryConfirmationWrite", policy => policy.Requirements.Add(
        new UploadResourceRequirement(UploadResourceAction.WriteDeliveryConfirmation)));
    options.AddPolicy("MenuPhotoRead", policy => policy.Requirements.Add(
        new UploadResourceRequirement(UploadResourceAction.ReadMenuPhoto)));
    options.AddPolicy("DeliveryConfirmationRead", policy => policy.Requirements.Add(
        new UploadResourceRequirement(UploadResourceAction.ReadDeliveryConfirmation)));
});

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/problem+json";
    await context.Response.WriteAsJsonAsync(new
    {
        type = "https://httpstatuses.com/500",
        title = "An unexpected error occurred.",
        status = 500,
        traceId = context.TraceIdentifier
    });
}));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
