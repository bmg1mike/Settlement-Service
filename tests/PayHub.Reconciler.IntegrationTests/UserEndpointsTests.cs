using System.Net;
using System.Net.Http.Json;
using Xunit;
using FluentAssertions;
using PayHub.Reconciler.Application.Dtos;

namespace PayHub.Reconciler.IntegrationTests;

public class UserEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public UserEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAllUsers_Should_ReturnOk()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateUser_Should_ReturnCreated()
    {
        // Arrange
        var client = _factory.CreateClient();
        var newUser = new CreateUserDto("John Doe", "john.doe@example.com");

        // Act
        var response = await client.PostAsJsonAsync("/api/users", newUser);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task HealthCheck_Should_ReturnHealthy()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
