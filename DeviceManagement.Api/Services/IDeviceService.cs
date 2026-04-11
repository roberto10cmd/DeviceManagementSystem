using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Services;

public interface IDeviceService
{
    Task<List<Device>> GetAllAsync();
    Task<List<Device>> SearchAsync(string query);
    Task<Device?> GetByIdAsync(string id);
    Task<Device> CreateAsync(CreateDeviceRequest request);
    Task<bool> UpdateAsync(string id, UpdateDeviceRequest request);
    Task<bool> DeleteAsync(string id);
    Task AssignToUserAsync(string deviceId, string userId);
    Task UnassignFromUserAsync(string deviceId, string userId);
}
