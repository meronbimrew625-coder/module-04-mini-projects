using System.Security.Claims;
using Day14FileUploads.Authorization;
using Day14FileUploads.Storage;
using Day14FileUploads.Uploads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Day14FileUploads.Controllers;

[ApiController]
[Route("api/uploads")]
[Produces("application/json")]
public sealed class UploadsController(
    IFileStorage storage,
    UploadRegistry registry,
    IAuthorizationService authorization) : ControllerBase
{
    /// <summary>Uploads or replaces a public restaurant menu photograph.</summary>
    /// <remarks>The restaurant ID comes from the authenticated claim, never from the request body.</remarks>
    [HttpPost("menu-photo")]
    [Authorize]
    [RequestSizeLimit(3 * 1024 * 1024)]
    [ProducesResponseType(typeof(UploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadMenuPhoto([FromForm] IFormFile file, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;
        var restaurantId = User.FindFirstValue("restaurant_id") ?? "restaurant-demo";
        var auth = await authorization.AuthorizeAsync(User, null,
            new UploadResourceRequirement(UploadResourceAction.WriteMenuPhoto));
        if (!auth.Succeeded) return Forbid();

        return await SaveAsync(file, UploadKind.MenuPhoto, userId, restaurantId, null, ct);
    }

    /// <summary>Uploads a private delivery confirmation for an order.</summary>
    [HttpPost("orders/{orderId}/delivery-confirmation")]
    [Authorize]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(UploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadDeliveryConfirmation(string orderId, [FromForm] IFormFile file, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;
        var auth = await authorization.AuthorizeAsync(User, null,
            new UploadResourceRequirement(UploadResourceAction.WriteDeliveryConfirmation));
        if (!auth.Succeeded) return Forbid();

        return await SaveAsync(file, UploadKind.DeliveryConfirmation, userId,
            User.FindFirstValue("restaurant_id") ?? "restaurant-demo", orderId, ct);
    }

    /// <summary>Reads a public menu photograph.</summary>
    [HttpGet("{id:guid}/menu-photo")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReadMenuPhoto(Guid id, CancellationToken ct)
    {
        var record = registry.Get(id);
        if (record is null || record.Kind != UploadKind.MenuPhoto) return NotFound();
        var auth = await authorization.AuthorizeAsync(User, record,
            new UploadResourceRequirement(UploadResourceAction.ReadMenuPhoto));
        if (!auth.Succeeded) return Forbid();

        var stream = await storage.OpenReadAsync(record.StoredFileName, ct);
        if (stream is null) return NotFound();
        Response.Headers.CacheControl = "public, max-age=3600";
        return File(stream, record.ContentType);
    }

    /// <summary>Reads a private delivery confirmation after resource authorization.</summary>
    [HttpGet("{id:guid}/delivery-confirmation")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReadDeliveryConfirmation(Guid id, CancellationToken ct)
    {
        var record = registry.Get(id);
        if (record is null || record.Kind != UploadKind.DeliveryConfirmation) return NotFound();
        var auth = await authorization.AuthorizeAsync(User, record,
            new UploadResourceRequirement(UploadResourceAction.ReadDeliveryConfirmation));
        if (!auth.Succeeded) return Forbid();

        var stream = await storage.OpenReadAsync(record.StoredFileName, ct);
        if (stream is null) return NotFound();
        Response.Headers.CacheControl = "private, no-store";
        return File(stream, record.ContentType);
    }

    private async Task<IActionResult> SaveAsync(
        IFormFile file, UploadKind kind, string userId, string restaurantId, string? orderId, CancellationToken ct)
    {
        try
        {
            var validated = await UploadValidation.ValidateAsync(file, kind, ct);
            var id = Guid.NewGuid();
            var storedName = $"{Guid.NewGuid():N}{validated.Extension}";
            var previous = registry.Get(id); // New ID means no previous record in this simple sample.
            await using var input = file.OpenReadStream();
            input.Position = 0;
            await storage.SaveAsync(storedName, input, ct);

            var record = new UploadRecord(id, userId, restaurantId, orderId, kind,
                storedName, Path.GetFileName(file.FileName), validated.ContentType, validated.Length);
            registry.Put(record);

            if (previous is not null) await storage.DeleteAsync(previous.StoredFileName, ct);
            return CreatedAtAction(nameof(ReadMenuPhoto), new { id },
                new UploadResponse(id, record.DisplayFileName, record.ContentType, record.Length));
        }
        catch (UploadValidationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Upload rejected",
                Detail = ex.Message,
                Status = 400,
                Extensions = { ["code"] = ex.Code }
            });
        }
        catch (ArgumentException)
        {
            return BadRequest(new ProblemDetails { Title = "Upload rejected", Status = 400 });
        }
    }
}

public sealed record UploadResponse(Guid Id, string DisplayFileName, string ContentType, long Length);
