using System.ComponentModel.DataAnnotations;

namespace DeviceManagement.Api.Models
{
    public class Device
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Manufacturer { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Type { get; set; } = string.Empty; // phone, tablet

        [Required]
        [StringLength(50)]
        public string OperatingSystem { get; set; } = string.Empty;

        [StringLength(20)]
        public string OsVersion { get; set; } = string.Empty;

        [StringLength(100)]
        public string Processor { get; set; } = string.Empty;

        public int RamAmount { get; set; } // în GB

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public int? UserId { get; set; } // nullable pentru dispozitive nealelocate
        
        public User? User { get; set; } // navigation property

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}