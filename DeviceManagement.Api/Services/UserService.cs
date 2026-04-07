using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Exceptions;
using DeviceManagement.Api.Models;
using DeviceManagement.Api.Repositories;

namespace DeviceManagement.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<User>> GetAllAsync() =>
        await _userRepository.GetAllAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await _userRepository.GetByIdAsync(id);

    public async Task<User> CreateAsync(CreateUserRequest request)
    {
        var user = new User
        {
            Name = request.Name,
            Role = request.Role,
            Location = request.Location
        };

        await _userRepository.CreateAsync(user);
        return user;
    }

    public async Task<bool> UpdateAsync(string id, UpdateUserRequest request)
    {
        var existing = await _userRepository.GetByIdAsync(id)
            ?? throw new Exceptions.NotFoundException("User", id);

        if (request.Name is not null) existing.Name = request.Name;
        if (request.Role is not null) existing.Role = request.Role;
        if (request.Location is not null) existing.Location = request.Location;

        return await _userRepository.UpdateAsync(id, existing);
    }

    public async Task<bool> DeleteAsync(string id) =>
        await _userRepository.DeleteAsync(id);
}
