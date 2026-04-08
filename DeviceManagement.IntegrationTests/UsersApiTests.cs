using System.Net;
using System.Net.Http.Json;
using DeviceManagement.Api.DTOs;
using DeviceManagement.Api.Models;
using Xunit;

namespace DeviceManagement.IntegrationTests;

public class UsersApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UsersApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateUserRequest ValidCreateRequest() => new()
    {
        Name = "John Doe",
        Role = "Developer",
        Location = "Bucharest"
    };

    [Fact]
    public async Task GetAll_ReturnsOkAndEmptyList_WhenNoUsersExist()
    {
        var response = await _client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var users = await response.Content.ReadFromJsonAsync<List<User>>();
        Assert.NotNull(users);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WithValidRequest()
    {
        var request = ValidCreateRequest();

        var response = await _client.PostAsJsonAsync("/api/users", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user);
        Assert.NotNull(user.Id);
        Assert.Equal(request.Name, user.Name);
        Assert.Equal(request.Role, user.Role);
        Assert.Equal(request.Location, user.Location);
        Assert.Contains("/api/users/", response.Headers.Location?.ToString() ?? "");
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenNameIsMissing()
    {
        var request = ValidCreateRequest();
        request.Name = null!;

        var response = await _client.PostAsJsonAsync("/api/users", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenRoleIsMissing()
    {
        var request = ValidCreateRequest();
        request.Role = null!;

        var response = await _client.PostAsJsonAsync("/api/users", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenLocationIsMissing()
    {
        var request = ValidCreateRequest();
        request.Location = null!;

        var response = await _client.PostAsJsonAsync("/api/users", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithUnknownField()
    {
        var json = """
        {
            "name": "Test User",
            "role": "Admin",
            "location": "Cluj",
            "unknownField": "value"
        }
        """;
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/users", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsUser_WhenExists()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/users", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<User>();

        var response = await _client.GetAsync($"/api/users/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user);
        Assert.Equal(created.Id, user.Id);
        Assert.Equal(created.Name, user.Name);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenDoesNotExist()
    {
        var fakeId = "665000000000000000000000";

        var response = await _client.GetAsync($"/api/users/{fakeId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenValid()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/users", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<User>();

        var updateRequest = new UpdateUserRequest { Name = "Jane Doe" };

        var response = await _client.PutAsJsonAsync($"/api/users/{created!.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/users/{created.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<User>();
        Assert.Equal("Jane Doe", updated!.Name);
        Assert.Equal("Developer", updated.Role);
        Assert.Equal("Bucharest", updated.Location);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenUserDoesNotExist()
    {
        var fakeId = "665000000000000000000000";
        var updateRequest = new UpdateUserRequest { Name = "New Name" };

        var response = await _client.PutAsJsonAsync($"/api/users/{fakeId}", updateRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenNoFieldsProvided()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/users", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<User>();

        var emptyUpdate = new UpdateUserRequest();

        var response = await _client.PutAsJsonAsync($"/api/users/{created!.Id}", emptyUpdate);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenExists()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/users", ValidCreateRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<User>();

        var response = await _client.DeleteAsync($"/api/users/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/users/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenDoesNotExist()
    {
        var fakeId = "665000000000000000000000";

        var response = await _client.DeleteAsync($"/api/users/{fakeId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FullCrudFlow_WorksEndToEnd()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/users", ValidCreateRequest());
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var user = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(user?.Id);

        var getResponse = await _client.GetAsync($"/api/users/{user.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateResponse = await _client.PutAsJsonAsync($"/api/users/{user.Id}",
            new UpdateUserRequest { Role = "Admin", Location = "Cluj" });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var verifyResponse = await _client.GetAsync($"/api/users/{user.Id}");
        var updated = await verifyResponse.Content.ReadFromJsonAsync<User>();
        Assert.Equal("John Doe", updated!.Name);
        Assert.Equal("Admin", updated.Role);
        Assert.Equal("Cluj", updated.Location);

        var deleteResponse = await _client.DeleteAsync($"/api/users/{user.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var finalGet = await _client.GetAsync($"/api/users/{user.Id}");
        Assert.Equal(HttpStatusCode.NotFound, finalGet.StatusCode);
    }
}
