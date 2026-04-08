using System.ComponentModel.DataAnnotations;

namespace DeviceManagement.Api.DTOs;

public class CreateDeviceRequest
{
    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string Manufacturer { get; set; } = null!;

    [Required]
    [RegularExpression("^(Phone|Tablet)$", ErrorMessage = "Type must be 'Phone' or 'Tablet'.")]
    public string Type { get; set; } = null!;

    [Required]
    public string OperatingSystem { get; set; } = null!;

    [Required]
    public string OsVersion { get; set; } = null!;

    [Required]
    public string Processor { get; set; } = null!;

    
    [Required]
    [Range(1, int.MaxValue)]
    public int RamAmountMB { get; set; }

    public string? Description { get; set; }

    public string? UserId { get; set; }
}
