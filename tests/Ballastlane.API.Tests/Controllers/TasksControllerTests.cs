using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ballastlane.Application.DTOs.Tasks;
using Ballastlane.Application.DTOs.Users;
using Ballastlane.Domain.Enums;
using FluentAssertions;

namespace Ballastlane.API.Tests.Controllers;

public class TasksControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TasksControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_WithoutAuth_ShouldReturnUnauthorized()
    {
        var response = await _client.GetAsync("/api/tasks");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_WithAuth_ShouldReturnOk()
    {
        await AuthenticateAsync();

        var response = await _client.GetAsync("/api/tasks");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedTask()
    {
        await AuthenticateAsync();
        var request = new CreateTaskRequest("Integration Test Task", "Desc", DateTime.UtcNow.AddDays(7));

        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var task = await response.Content.ReadFromJsonAsync<TaskResponse>();
        task!.Title.Should().Be("Integration Test Task");
    }

    [Fact]
    public async Task FullCrudCycle_ShouldWork()
    {
        await AuthenticateAsync();

        var createResponse = await _client.PostAsJsonAsync("/api/tasks",
            new CreateTaskRequest("CRUD Task", "Original", DateTime.UtcNow.AddDays(7)));
        var created = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();

        var getResponse = await _client.GetAsync($"/api/tasks/{created!.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updateResponse = await _client.PutAsJsonAsync($"/api/tasks/{created.Id}",
            new UpdateTaskRequest("Updated CRUD Task", "Modified", TaskItemStatus.InProgress, DateTime.UtcNow.AddDays(14)));
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<TaskResponse>();
        updated!.Title.Should().Be("Updated CRUD Task");

        var deleteResponse = await _client.DeleteAsync($"/api/tasks/{created.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getDeletedResponse = await _client.GetAsync($"/api/tasks/{created.Id}");
        getDeletedResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnOkWithoutAuth()
    {
        var response = await _client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task AuthenticateAsync()
    {
        var email = $"auth-{Guid.NewGuid()}@email.com";
        await _client.PostAsJsonAsync("/api/auth/register",
            new CreateUserRequest(email, "Password1!", "Auth User"));

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest(email, "Password1!"));
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login!.Token);
    }
}
