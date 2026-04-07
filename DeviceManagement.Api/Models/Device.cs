using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DeviceManagement.Api.Models;

public class Device
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string OperatingSystem { get; set; } = null!;

    public string OsVersion { get; set; } = null!;

    public string Processor { get; set; } = null!;

    public int RamAmountMB { get; set; }

    public string? Description { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string? UserId { get; set; }
}
