using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Services;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(string id);
    Task<User> CreateAsync(CreateUserRequest request);
    Task<bool> UpdateAsync(string id, UpdateUserRequest request);
    Task<bool> DeleteAsync(string id);
}
