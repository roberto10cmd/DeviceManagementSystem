using Microsoft.EntityFrameworkCore;
using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Data
{
    public class DeviceManagementContext : DbContext
    {
        public DeviceManagementContext(DbContextOptions<DeviceManagementContext> options) : base(options)
        {
        }

        public DbSet<Device> Devices { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Role).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Location).IsRequired().HasMaxLength(100);
                entity.Property(u => u.CreatedAt).IsRequired();
                entity.Property(u => u.UpdatedAt).IsRequired();
            });

            // Device configuration
            modelBuilder.Entity<Device>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Manufacturer).IsRequired().HasMaxLength(50);
                entity.Property(d => d.Type).IsRequired().HasMaxLength(20);
                entity.Property(d => d.OperatingSystem).IsRequired().HasMaxLength(50);
                entity.Property(d => d.OsVersion).HasMaxLength(20);
                entity.Property(d => d.Processor).HasMaxLength(100);
                entity.Property(d => d.Description).HasMaxLength(500);
                entity.Property(d => d.CreatedAt).IsRequired();
                entity.Property(d => d.UpdatedAt).IsRequired();

                // Foreign key relationship
                entity.HasOne(d => d.User)
                      .WithMany(u => u.Devices)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.SetNull); // Când un user e șters, dispozitivele rămân dar UserId devine null
            });

            // Seed data pentru development
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "John Doe",
                    Role = "Software Developer",
                    Location = "Bucharest",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Role = "Project Manager",
                    Location = "Cluj-Napoca",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Id = 3,
                    Name = "Mike Johnson",
                    Role = "QA Engineer",
                    Location = "Timișoara",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            // Devices
            modelBuilder.Entity<Device>().HasData(
                new Device
                {
                    Id = 1,
                    Name = "iPhone 14 Pro",
                    Manufacturer = "Apple",
                    Type = "phone",
                    OperatingSystem = "iOS",
                    OsVersion = "17.2",
                    Processor = "A16 Bionic",
                    RamAmount = 6,
                    Description = "Company phone for software development",
                    UserId = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Device
                {
                    Id = 2,
                    Name = "iPad Air",
                    Manufacturer = "Apple",
                    Type = "tablet",
                    OperatingSystem = "iPadOS",
                    OsVersion = "17.2",
                    Processor = "M1",
                    RamAmount = 8,
                    Description = "Tablet pentru prezentări și design",
                    UserId = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Device
                {
                    Id = 3,
                    Name = "Samsung Galaxy S23",
                    Manufacturer = "Samsung",
                    Type = "phone",
                    OperatingSystem = "Android",
                    OsVersion = "14",
                    Processor = "Snapdragon 8 Gen 2",
                    RamAmount = 8,
                    Description = "Android testing device",
                    UserId = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Device
                {
                    Id = 4,
                    Name = "iPhone 13",
                    Manufacturer = "Apple",
                    Type = "phone",
                    OperatingSystem = "iOS",
                    OsVersion = "17.1",
                    Processor = "A15 Bionic",
                    RamAmount = 4,
                    Description = "Backup testing device",
                    UserId = null, // dispozitiv nealocat
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );
        }
    }
}