using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Exceptions;
using DeviceManagement.Api.Models;
using DeviceManagement.Api.Repositories;
using System.Text.RegularExpressions;

namespace DeviceManagement.Api.Services;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _deviceRepository;
    private static readonly Regex NonAlphaNumericRegex = new("[^\\p{L}\\p{Nd}\\s]+", RegexOptions.Compiled);
    private static readonly Regex MultiSpaceRegex = new("\\s+", RegexOptions.Compiled);

    public DeviceService(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<List<Device>> GetAllAsync() =>
        await _deviceRepository.GetAllAsync();

    public async Task<List<Device>> SearchAsync(string query)
    {
        var normalizedQuery = NormalizeText(query);
        if (string.IsNullOrWhiteSpace(normalizedQuery))
        {
            return [];
        }

        var queryTokens = Tokenize(normalizedQuery);
        if (queryTokens.Count == 0)
        {
            return [];
        }

        var devices = await _deviceRepository.GetAllAsync();

        var ranked = devices
            .Select(device => new
            {
                Device = device,
                Score = ComputeScore(device, normalizedQuery, queryTokens)
            })
            .Where(item => item.Score > 0)
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.Device.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Device.Id ?? string.Empty, StringComparer.OrdinalIgnoreCase)
            .Select(item => item.Device)
            .ToList();

        return ranked;
    }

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

    private static int ComputeScore(Device device, string normalizedQuery, HashSet<string> queryTokens)
    {
        var nameText = NormalizeText(device.Name);
        var manufacturerText = NormalizeText(device.Manufacturer);
        var processorText = NormalizeText(device.Processor);
        var ramText = BuildRamText(device.RamAmountMB);

        var nameTokens = Tokenize(nameText);
        var manufacturerTokens = Tokenize(manufacturerText);
        var processorTokens = Tokenize(processorText);
        var ramTokens = BuildRamTokens(device.RamAmountMB);

        var score = 0;

        foreach (var token in queryTokens)
        {
            if (nameTokens.Contains(token))
            {
                score += 40;
            }
            else if (nameText.Contains(token, StringComparison.Ordinal))
            {
                score += 20;
            }

            if (manufacturerTokens.Contains(token))
            {
                score += 25;
            }
            else if (manufacturerText.Contains(token, StringComparison.Ordinal))
            {
                score += 12;
            }

            if (processorTokens.Contains(token))
            {
                score += 18;
            }
            else if (processorText.Contains(token, StringComparison.Ordinal))
            {
                score += 9;
            }

            if (ramTokens.Contains(token))
            {
                score += 12;
            }
            else if (ramText.Contains(token, StringComparison.Ordinal))
            {
                score += 6;
            }
        }

        if (nameText.Contains(normalizedQuery, StringComparison.Ordinal))
        {
            score += 30;
        }

        if (manufacturerText.Contains(normalizedQuery, StringComparison.Ordinal))
        {
            score += 15;
        }

        if (processorText.Contains(normalizedQuery, StringComparison.Ordinal))
        {
            score += 10;
        }

        return score;
    }

    private static HashSet<string> Tokenize(string text)
    {
        return text
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.Ordinal);
    }

    private static string NormalizeText(string value)
    {
        var lowered = value.ToLowerInvariant().Trim();
        var withoutPunctuation = NonAlphaNumericRegex.Replace(lowered, " ");
        return MultiSpaceRegex.Replace(withoutPunctuation, " ").Trim();
    }

    private static HashSet<string> BuildRamTokens(int ramMb)
    {
        var ramGbRounded = (int)Math.Round(ramMb / 1024d, MidpointRounding.AwayFromZero);

        return new HashSet<string>(StringComparer.Ordinal)
        {
            ramMb.ToString(),
            $"{ramMb}mb",
            $"{ramGbRounded}gb"
        };
    }

    private static string BuildRamText(int ramMb)
    {
        var ramGbRounded = (int)Math.Round(ramMb / 1024d, MidpointRounding.AwayFromZero);
        return $"{ramMb} mb {ramGbRounded} gb";
    }
}
