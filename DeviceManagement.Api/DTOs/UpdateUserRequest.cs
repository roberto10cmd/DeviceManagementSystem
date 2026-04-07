using System.ComponentModel.DataAnnotations;

namespace DeviceManagement.Api.DTOs;

public class UpdateUserRequest : IValidatableObject
{
    public string? Name { get; set; }

    public string? Role { get; set; }

    public string? Location { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name is null && Role is null && Location is null)
        {
            yield return new ValidationResult(
                "At least one field (name, role, location) must be provided.",
                [nameof(Name), nameof(Role), nameof(Location)]);
        }
    }
}
