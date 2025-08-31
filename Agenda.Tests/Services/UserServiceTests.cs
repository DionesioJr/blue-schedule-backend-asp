using Agenda.Application.Services;
using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Agenda.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _userService = new UserService(_mockUserRepository.Object);
    }

    [Fact]
    public async Task GetUserByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var userId = 1;
        var user = new User
        {
            Id = userId,
            Name = "Test User",
            Email = "test@example.com",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(userId);
        result.Name.Should().Be("Test User");
        result.Email.Should().Be("test@example.com");

        _mockUserRepository.Verify(x => x.GetByIdAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetUserByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = 999;
        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        result.Should().BeNull();
        _mockUserRepository.Verify(x => x.GetByIdAsync(userId), Times.Once);
    }

    [Fact]
    public async Task GetUserByEmailAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var email = "test@example.com";
        var user = new User
        {
            Id = 1,
            Name = "Test User",
            Email = email,
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByEmailAsync(email);

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be(email);
        result.Name.Should().Be("Test User");

        _mockUserRepository.Verify(x => x.GetByEmailAsync(email), Times.Once);
    }

    [Fact]
    public async Task GetUserByUuidAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var uuid = Guid.NewGuid();
        var user = new User
        {
            Id = 1,
            Uuid = uuid,
            Name = "Test User",
            Email = "test@example.com",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.GetByUuidAsync(uuid))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetUserByUuidAsync(uuid);

        // Assert
        result.Should().NotBeNull();
        result!.Uuid.Should().Be(uuid);
        result.Name.Should().Be("Test User");

        _mockUserRepository.Verify(x => x.GetByUuidAsync(uuid), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldReturnUser_WhenValidUser()
    {
        // Arrange
        var user = new User
        {
            Name = "New User",
            Email = "new@example.com",
            PasswordHash = "hashedpassword",
            IsActive = true
        };

        var createdUser = new User
        {
            Id = 1,
            Name = "New User",
            Email = "new@example.com",
            PasswordHash = "hashedpassword",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.EmailExistsAsync(user.Email))
            .ReturnsAsync(false);
        _mockUserRepository.Setup(x => x.AddAsync(user))
            .ReturnsAsync(createdUser);

        // Act
        var result = await _userService.CreateUserAsync(user);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Name.Should().Be("New User");
        result.Email.Should().Be("new@example.com");

        _mockUserRepository.Verify(x => x.EmailExistsAsync(user.Email), Times.Once);
        _mockUserRepository.Verify(x => x.AddAsync(user), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        var user = new User
        {
            Name = "New User",
            Email = "existing@example.com",
            PasswordHash = "hashedpassword",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.EmailExistsAsync(user.Email))
            .ReturnsAsync(true);

        // Act & Assert
        await _userService.Invoking(s => s.CreateUserAsync(user))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Email já está em uso");

        _mockUserRepository.Verify(x => x.EmailExistsAsync(user.Email), Times.Once);
        _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldUpdateUser_WhenValidUser()
    {
        // Arrange
        var existingUser = new User
        {
            Id = 1,
            Name = "Original User",
            Email = "original@example.com",
            PasswordHash = "hashedpassword",
            IsActive = true
        };

        var updatedUser = new User
        {
            Id = 1,
            Name = "Updated User",
            Email = "updated@example.com",
            PasswordHash = "hashedpassword",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(updatedUser.Id))
            .ReturnsAsync(existingUser);
        _mockUserRepository.Setup(x => x.GetByEmailAsync(updatedUser.Email))
            .ReturnsAsync((User?)null);
        _mockUserRepository.Setup(x => x.UpdateAsync(updatedUser))
            .Returns(Task.CompletedTask);

        // Act
        await _userService.UpdateUserAsync(updatedUser);

        // Assert
        _mockUserRepository.Verify(x => x.GetByIdAsync(updatedUser.Id), Times.Once);
        _mockUserRepository.Verify(x => x.GetByEmailAsync(updatedUser.Email), Times.Once);
        _mockUserRepository.Verify(x => x.UpdateAsync(updatedUser), Times.Once);
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldThrowException_WhenUserNotFound()
    {
        // Arrange
        var user = new User
        {
            Id = 999,
            Name = "Non-existent User",
            Email = "nonexistent@example.com"
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _userService.Invoking(s => s.UpdateUserAsync(user))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("Usuário não encontrado");

        _mockUserRepository.Verify(x => x.GetByIdAsync(user.Id), Times.Once);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        var existingUser = new User
        {
            Id = 1,
            Name = "User 1",
            Email = "user1@example.com"
        };

        var otherUser = new User
        {
            Id = 2,
            Name = "User 2",
            Email = "user2@example.com"
        };

        var updatedUser = new User
        {
            Id = 1,
            Name = "User 1 Updated",
            Email = "user2@example.com" // Trying to use email from user 2
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(updatedUser.Id))
            .ReturnsAsync(existingUser);
        _mockUserRepository.Setup(x => x.GetByEmailAsync(updatedUser.Email))
            .ReturnsAsync(otherUser);

        // Act & Assert
        await _userService.Invoking(s => s.UpdateUserAsync(updatedUser))
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Email já está em uso por outro usuário");

        _mockUserRepository.Verify(x => x.GetByIdAsync(updatedUser.Id), Times.Once);
        _mockUserRepository.Verify(x => x.GetByEmailAsync(updatedUser.Email), Times.Once);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldSoftDeleteUser_WhenUserExists()
    {
        // Arrange
        var userId = 1;
        var user = new User
        {
            Id = userId,
            Name = "User to Delete",
            Email = "delete@example.com",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(x => x.UpdateAsync(user))
            .Returns(Task.CompletedTask);

        // Act
        await _userService.DeleteUserAsync(userId);

        // Assert
        user.IsActive.Should().BeFalse(); // Soft delete
        _mockUserRepository.Verify(x => x.GetByIdAsync(userId), Times.Once);
        _mockUserRepository.Verify(x => x.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldThrowException_WhenUserNotFound()
    {
        // Arrange
        var userId = 999;
        _mockUserRepository.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _userService.Invoking(s => s.DeleteUserAsync(userId))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("Usuário não encontrado");

        _mockUserRepository.Verify(x => x.GetByIdAsync(userId), Times.Once);
        _mockUserRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task EmailExistsAsync_ShouldReturnTrue_WhenEmailExists()
    {
        // Arrange
        var email = "existing@example.com";
        _mockUserRepository.Setup(x => x.EmailExistsAsync(email))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.EmailExistsAsync(email);

        // Assert
        result.Should().BeTrue();
        _mockUserRepository.Verify(x => x.EmailExistsAsync(email), Times.Once);
    }

    [Fact]
    public async Task EmailExistsAsync_ShouldReturnFalse_WhenEmailDoesNotExist()
    {
        // Arrange
        var email = "nonexistent@example.com";
        _mockUserRepository.Setup(x => x.EmailExistsAsync(email))
            .ReturnsAsync(false);

        // Act
        var result = await _userService.EmailExistsAsync(email);

        // Assert
        result.Should().BeFalse();
        _mockUserRepository.Verify(x => x.EmailExistsAsync(email), Times.Once);
    }
}