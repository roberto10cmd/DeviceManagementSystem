using System.ComponentModel.DataAnnotations;

namespace DeviceManagement.Api.DTOs;

public class UpdateDeviceRequest : IValidatableObject
{
    public string? Name { get; set; }

    public string? Manufacturer { get; set; }

    [RegularExpression("^(Phone|Tablet)$", ErrorMessage = "Type must be 'Phone' or 'Tablet'.")]
    public string? Type { get; set; }

    public string? OperatingSystem { get; set; }

    public string? OsVersion { get; set; }

    public string? Processor { get; set; }

    [Range(1, int.MaxValue)]
    public int? RamAmountMB { get; set; }

    public string? Description { get; set; }

    public string? UserId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name is null && Manufacturer is null && Type is null &&
            OperatingSystem is null && OsVersion is null && Processor is null &&
            RamAmountMB is null && Description is null && UserId is null)
        {
            yield return new ValidationResult(
                "At least one field must be provided for update.");
        }
    }
}
