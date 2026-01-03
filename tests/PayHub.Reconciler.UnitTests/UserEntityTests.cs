using Xunit;
using FluentAssertions;
using PayHub.Reconciler.Domain.Entities;

namespace PayHub.Reconciler.UnitTests;

public class UserEntityTests
{
    [Fact]
    public void User_Should_BeCreated_WithValidData()
    {
        // Arrange
        var name = "John Doe";
        var email = "john.doe@example.com";

        // Act
        var user = new User(name, email);

        // Assert
        user.Should().NotBeNull();
        user.Name.Should().Be(name);
        user.Email.Should().Be(email);
        user.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void User_Should_ThrowException_WhenNameIsEmpty()
    {
        // Arrange
        var name = "";
        var email = "john.doe@example.com";

        // Act & Assert
        var act = () => new User(name, email);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void User_Should_BeDeleted_WhenDeleteIsCalled()
    {
        // Arrange
        var user = new User("John Doe", "john.doe@example.com");

        // Act
        user.Delete("admin");

        // Assert
        user.IsDeleted.Should().BeTrue();
        user.DeletedBy.Should().Be("admin");
    }
}
