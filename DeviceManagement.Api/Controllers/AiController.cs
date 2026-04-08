using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeviceManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IAiDescriptionService _aiDescriptionService;

    public AiController(IAiDescriptionService aiDescriptionService)
    {
        _aiDescriptionService = aiDescriptionService;
    }

    [HttpPost("device-description")]
    public async Task<IActionResult> GenerateDeviceDescription([FromBody] GenerateDeviceDescriptionRequest request, CancellationToken cancellationToken)
    {
        var description = await _aiDescriptionService.GenerateDescriptionAsync(request, cancellationToken);
        return Ok(new GenerateDeviceDescriptionResponse
        {
            Description = description
        });
    }
}