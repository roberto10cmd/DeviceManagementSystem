using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Exceptions;
using DeviceManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DeviceManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _deviceService;

    public DevicesController(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var devices = await _deviceService.GetAllAsync();
        return Ok(devices);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new ArgumentException("Query is required.");
        }

        var devices = await _deviceService.SearchAsync(query);
        return Ok(devices);
    }

    [HttpGet("{id:length(24)}")]
    public async Task<IActionResult> GetById(string id)
    {
        var device = await _deviceService.GetByIdAsync(id)
            ?? throw new NotFoundException("Device", id);
        return Ok(device);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeviceRequest request)
    {
        var device = await _deviceService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = device.Id }, device);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateDeviceRequest request)
    {
        await _deviceService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _deviceService.DeleteAsync(id);
        if (!deleted) throw new NotFoundException("Device", id);
        return NoContent();
    }

    [HttpPost("{id:length(24)}/assign")]
    public async Task<IActionResult> AssignToCurrentUser(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new ArgumentException("Authenticated user id is missing.");

        await _deviceService.AssignToUserAsync(id, userId);
        return NoContent();
    }

    [HttpPost("{id:length(24)}/unassign")]
    public async Task<IActionResult> UnassignFromCurrentUser(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new ArgumentException("Authenticated user id is missing.");

        await _deviceService.UnassignFromUserAsync(id, userId);
        return NoContent();
    }
}
