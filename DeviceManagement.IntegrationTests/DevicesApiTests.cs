using System.Net;
using System.Net.Http.Json;
using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Models;
using Xunit;

namespace DeviceManagement.IntegrationTests;

public class DevicesApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public DevicesApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateDeviceRequest ValidCreateRequest() => new()
    {
        Name = "Galaxy S24",
        Manufacturer = "Samsung",
        Type = "Phone",
        OperatingSystem = "Android",
        OsVersion = "14",
        Processor = "Snapdragon 8 Gen 3",
        RamAmountMB = 8192,
        Description = "Flagship phone"
    };

    [Fact]
    public async Task GetAll_ReturnsOkAndEmptyList_WhenNoDevicesExist()
    {
        var response = await _client.GetAsync("/api/devices");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var devices = await response.Content.ReadFromJsonAsync<List<Device>>();
        Assert.NotNull(devices);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WithValidRequest()
    {
        var request = ValidCreateRequest();

        var response = await _client.PostAsJsonAsync("/api/devices", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var device = await response.Content.ReadFromJsonAsync<Device>();
        Assert.NotNull(device);
        Assert.NotNull(device.Id);
        Assert.Equal(request.Name, device.Name);
        Assert.Equal(request.Manufacturer, device.Manufacturer);
        Assert.Equal(request.Type, device.Type);
        Assert.Equal(request.RamAmountMB, device.RamAmountMB);
        Assert.Contains("/api/devices/", response.Headers.Location?.ToString() ?? "");
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenNameIsMissing()
    {
        var request = ValidCreateRequest();
        request.Name = null!;

        var response = await _client.PostAsJsonAsync("/api/devices", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenTypeIsInvalid()
    {
        var request = ValidCreateRequest();
        request.Type = "Laptop";

        var response = await _client.PostAsJsonAsync("/api/devices", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenRamIsZero()
    {
        var request = ValidCreateRequest();
        request.RamAmountMB = 0;

        var response = await _client.PostAsJsonAsync("/api/devices", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithUnknownField()
    {
        var json = """
        {
            "name": "Test",
            "manufacturer": "Test",
            "type": "Phone",
            "operatingSystem": "Android",
            "osVersion": "14",
            "processor": "Test",
            "ramAmountMB": 4096,
            "unknownField": "value"
        }
        """;
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/devices", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsDevice_WhenExists()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/devices", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<Device>();

        var response = await _client.GetAsync($"/api/devices/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var device = await response.Content.ReadFromJsonAsync<Device>();
        Assert.NotNull(device);
        Assert.Equal(created.Id, device.Id);
        Assert.Equal(created.Name, device.Name);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenDoesNotExist()
    {
        var fakeId = "665000000000000000000000";

        var response = await _client.GetAsync($"/api/devices/{fakeId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenValid()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/devices", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<Device>();

        var updateRequest = new UpdateDeviceRequest { Name = "Galaxy S24 Ultra" };

        var response = await _client.PutAsJsonAsync($"/api/devices/{created!.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify the update persisted
        var getResponse = await _client.GetAsync($"/api/devices/{created.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<Device>();
        Assert.Equal("Galaxy S24 Ultra", updated!.Name);
        Assert.Equal("Samsung", updated.Manufacturer);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenDeviceDoesNotExist()
    {
        var fakeId = "665000000000000000000000";
        var updateRequest = new UpdateDeviceRequest { Name = "New Name" };

        var response = await _client.PutAsJsonAsync($"/api/devices/{fakeId}", updateRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenNoFieldsProvided()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/devices", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<Device>();

        var emptyUpdate = new UpdateDeviceRequest();

        var response = await _client.PutAsJsonAsync($"/api/devices/{created!.Id}", emptyUpdate);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenTypeIsInvalid()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/devices", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<Device>();

        var updateRequest = new UpdateDeviceRequest { Type = "Laptop" };

        var response = await _client.PutAsJsonAsync($"/api/devices/{created!.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenExists()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/devices", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<Device>();

        var response = await _client.DeleteAsync($"/api/devices/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/devices/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenDoesNotExist()
    {
        var fakeId = "665000000000000000000000";

        var response = await _client.DeleteAsync($"/api/devices/{fakeId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FullCrudFlow_WorksEndToEnd()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/devices", ValidCreateRequest());
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var device = await createResponse.Content.ReadFromJsonAsync<Device>();
        Assert.NotNull(device?.Id);

        var getResponse = await _client.GetAsync($"/api/devices/{device.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateResponse = await _client.PutAsJsonAsync($"/api/devices/{device.Id}",
            new UpdateDeviceRequest { Name = "Updated Device", Type = "Tablet" });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var verifyResponse = await _client.GetAsync($"/api/devices/{device.Id}");
        var updated = await verifyResponse.Content.ReadFromJsonAsync<Device>();
        Assert.Equal("Updated Device", updated!.Name);
        Assert.Equal("Tablet", updated.Type);

        var deleteResponse = await _client.DeleteAsync($"/api/devices/{device.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var finalGet = await _client.GetAsync($"/api/devices/{device.Id}");
        Assert.Equal(HttpStatusCode.NotFound, finalGet.StatusCode);
    }
}
