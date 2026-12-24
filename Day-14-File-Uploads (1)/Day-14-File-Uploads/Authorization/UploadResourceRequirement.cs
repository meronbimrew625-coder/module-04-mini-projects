using Microsoft.AspNetCore.Authorization;

namespace Day14FileUploads.Authorization;

public enum UploadResourceAction { WriteMenuPhoto, ReadMenuPhoto, WriteDeliveryConfirmation, ReadDeliveryConfirmation }

public sealed class UploadResourceRequirement(UploadResourceAction action) : IAuthorizationRequirement
{
    public UploadResourceAction Action { get; } = action;
}
