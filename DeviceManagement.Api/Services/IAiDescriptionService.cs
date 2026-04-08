using DeviceManagement.Api.DTOs;

namespace DeviceManagement.Api.Services;

public interface IAiDescriptionService
{
    Task<string> GenerateDescriptionAsync(GenerateDeviceDescriptionRequest request, CancellationToken cancellationToken = default);
}