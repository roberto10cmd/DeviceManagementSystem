using System.ComponentModel.DataAnnotations;

namespace DeviceManagement.Api.DTOs;

public class GenerateDeviceDescriptionRequest
{
    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string Manufacturer { get; set; } = null!;

    [Required]
    public string Type { get; set; } = null!;

    [Required]
    public string OperatingSystem { get; set; } = null!;

    [Required]
    public string OsVersion { get; set; } = null!;

    [Required]
    public string Processor { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int RamAmountMB { get; set; }
}