using DeviceManagement.Api.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DeviceManagement.Api.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly IMongoCollection<Device> _devices;

    public DeviceRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _devices = database.GetCollection<Device>("Devices");
    }

    public async Task<List<Device>> GetAllAsync() =>
        await _devices.Find(_ => true).ToListAsync();

    public async Task<Device?> GetByIdAsync(string id) =>
        ObjectId.TryParse(id, out _)
            ? await _devices.Find(d => d.Id == id).FirstOrDefaultAsync()
            : null;

    public async Task CreateAsync(Device device) =>
        await _devices.InsertOneAsync(device);

    public async Task<bool> UpdateAsync(string id, Device device)
    {
        var result = await _devices.ReplaceOneAsync(d => d.Id == id, device);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _devices.DeleteOneAsync(d => d.Id == id);
        return result.DeletedCount > 0;
    }
}
