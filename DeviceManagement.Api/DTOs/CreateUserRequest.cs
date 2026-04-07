using System.ComponentModel.DataAnnotations;

namespace DeviceManagement.Api.DTOs;

public class CreateUserRequest
{
    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string Role { get; set; } = null!;

    [Required]
    public string Location { get; set; } = null!;
}
