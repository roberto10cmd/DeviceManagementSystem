using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Exceptions;
using DeviceManagement.Api.Models;
using DeviceManagement.Api.Repositories;

namespace DeviceManagement.Api.Services;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _deviceRepository;

    public DeviceService(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<List<Device>> GetAllAsync() =>
        await _deviceRepository.GetAllAsync();

    public async Task<Device?> GetByIdAsync(string id) =>
        await _deviceRepository.GetByIdAsync(id);

    public async Task<Device> CreateAsync(CreateDeviceRequest request)
    {
        var device = new Device
        {
            Name = request.Name,
            Manufacturer = request.Manufacturer,
            Type = request.Type,
            OperatingSystem = request.OperatingSystem,
            OsVersion = request.OsVersion,
            Processor = request.Processor,
            RamAmountMB = request.RamAmountMB,
            Description = request.Description,
            UserId = request.UserId
        };

        await _deviceRepository.CreateAsync(device);
        return device;
    }

    public async Task<bool> UpdateAsync(string id, UpdateDeviceRequest request)
    {
        var existing = await _deviceRepository.GetByIdAsync(id)
            ?? throw new Exceptions.NotFoundException("Device", id);

        if (request.Name is not null) existing.Name = request.Name;
        if (request.Manufacturer is not null) existing.Manufacturer = request.Manufacturer;
        if (request.Type is not null) existing.Type = request.Type;
        if (request.OperatingSystem is not null) existing.OperatingSystem = request.OperatingSystem;
        if (request.OsVersion is not null) existing.OsVersion = request.OsVersion;
        if (request.Processor is not null) existing.Processor = request.Processor;
        if (request.RamAmountMB.HasValue) existing.RamAmountMB = request.RamAmountMB.Value;
        if (request.Description is not null) existing.Description = request.Description;
        if (request.UserId is not null) existing.UserId = request.UserId;

        return await _deviceRepository.UpdateAsync(id, existing);
    }

    public async Task<bool> DeleteAsync(string id) =>
        await _deviceRepository.DeleteAsync(id);

    public async Task AssignToUserAsync(string deviceId, string userId)
    {
        var device = await _deviceRepository.GetByIdAsync(deviceId)
            ?? throw new NotFoundException("Device", deviceId);

        if (!string.IsNullOrWhiteSpace(device.UserId))
        {
            if (device.UserId == userId)
            {
                throw new ArgumentException("Device is already assigned to your account.");
            }

            throw new ArgumentException("Device is already assigned to another user.");
        }

        device.UserId = userId;
        await _deviceRepository.UpdateAsync(deviceId, device);
    }

    public async Task UnassignFromUserAsync(string deviceId, string userId)
    {
        var device = await _deviceRepository.GetByIdAsync(deviceId)
            ?? throw new NotFoundException("Device", deviceId);

        if (string.IsNullOrWhiteSpace(device.UserId))
        {
            throw new ArgumentException("Device is not assigned.");
        }

        if (device.UserId != userId)
        {
            throw new ForbiddenException("You can unassign only devices assigned to your account.");
        }

        device.UserId = null;
        await _deviceRepository.UpdateAsync(deviceId, device);
    }
}
