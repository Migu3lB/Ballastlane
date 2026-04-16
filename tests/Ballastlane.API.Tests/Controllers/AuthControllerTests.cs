using System.Net;
using System.Net.Http.Json;
using Ballastlane.Application.DTOs.Users;
using FluentAssertions;

namespace Ballastlane.API.Tests.Controllers;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturnCreated()
    {
        var request = new CreateUserRequest($"reg-{Guid.NewGuid()}@email.com", "Password1!", "Test User");

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var user = await response.Content.ReadFromJsonAsync<UserResponse>();
        user!.Email.Should().Contain("@email.com");
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturnUnprocessable()
    {
        var email = $"dup-{Guid.NewGuid()}@email.com";
        var request = new CreateUserRequest(email, "Password1!", "Test User");

        await _client.PostAsJsonAsync("/api/auth/register", request);
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Register_WithInvalidData_ShouldReturnBadRequest()
    {
        var request = new CreateUserRequest("", "", "");

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        var email = $"login-{Guid.NewGuid()}@email.com";
        await _client.PostAsJsonAsync("/api/auth/register", new CreateUserRequest(email, "Password1!", "Login User"));

        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Password1!"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        login!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShouldReturnUnprocessable()
    {
        var email = $"wrong-{Guid.NewGuid()}@email.com";
        await _client.PostAsJsonAsync("/api/auth/register", new CreateUserRequest(email, "Password1!", "User"));

        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "WrongPass1!"));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }
}
