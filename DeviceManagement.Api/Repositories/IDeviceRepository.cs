using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Repositories;

public interface IDeviceRepository
{
    Task<List<Device>> GetAllAsync();
    Task<Device?> GetByIdAsync(string id);
    Task CreateAsync(Device device);
    Task<bool> UpdateAsync(string id, Device device);
    Task<bool> DeleteAsync(string id);
}
