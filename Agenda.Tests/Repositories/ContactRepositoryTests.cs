using Agenda.Domain.Entities;
using Agenda.Infrastructure.Data;
using Agenda.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Tests.Repositories;

public class ContactRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ContactRepository _repository;
    private readonly User _testUser;

    public ContactRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ContactRepository(_context);

        _testUser = new User
        {
            Name = "Test User",
            Email = "testuser@example.com",
            PasswordHash = "hashedpassword",
            IsActive = true
        };
        _context.Users.Add(_testUser);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "Test Contact",
            Email = "contact@example.com",
            Phone = "123456789",
            Status = "Active",
            UserId = _testUser.Id
        };
        
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(contact.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Contact");
        result.Email.Should().Be("contact@example.com");
        result.Phone.Should().Be("123456789");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenContactDoesNotExist()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnUserContacts()
    {
        // Arrange
        var contacts = new[]
        {
            new Contact { Name = "Contact 1", Email = "c1@test.com", Phone = "111", Status = "Active", UserId = _testUser.Id },
            new Contact { Name = "Contact 2", Email = "c2@test.com", Phone = "222", Status = "Active", UserId = _testUser.Id },
            new Contact { Name = "Contact 3", Email = "c3@test.com", Phone = "333", Status = "Active", UserId = _testUser.Id }
        };
        
        _context.Contacts.AddRange(contacts);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByUserIdAsync(_testUser.Id);

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain(c => c.Name == "Contact 1");
        result.Should().Contain(c => c.Name == "Contact 2");
        result.Should().Contain(c => c.Name == "Contact 3");
    }

    [Fact]
    public async Task GetFavoritesByUserIdAsync_ShouldReturnOnlyFavoriteContacts()
    {
        // Arrange
        var contacts = new[]
        {
            new Contact { Name = "Favorite 1", Email = "f1@test.com", Phone = "111", Status = "Active", Favorite = true, UserId = _testUser.Id },
            new Contact { Name = "Regular", Email = "r1@test.com", Phone = "222", Status = "Active", Favorite = false, UserId = _testUser.Id },
            new Contact { Name = "Favorite 2", Email = "f2@test.com", Phone = "333", Status = "Active", Favorite = true, UserId = _testUser.Id }
        };
        
        _context.Contacts.AddRange(contacts);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetFavoritesByUserIdAsync(_testUser.Id);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(c => c.Name == "Favorite 1");
        result.Should().Contain(c => c.Name == "Favorite 2");
        result.Should().NotContain(c => c.Name == "Regular");
    }

    [Fact]
    public async Task SearchContactsAsync_ShouldReturnMatchingContacts()
    {
        // Arrange
        var contacts = new[]
        {
            new Contact { Name = "John Doe", Email = "john@example.com", Phone = "111", Status = "Active", UserId = _testUser.Id },
            new Contact { Name = "Jane Smith", Email = "jane@example.com", Phone = "222", Status = "Active", UserId = _testUser.Id },
            new Contact { Name = "Bob Johnson", Email = "bob@test.com", Phone = "333", Status = "Active", UserId = _testUser.Id }
        };
        
        _context.Contacts.AddRange(contacts);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.SearchContactsAsync(_testUser.Id, "John", 0, 10);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(c => c.Name == "John Doe");
        result.Should().Contain(c => c.Name == "Bob Johnson");
        result.Should().NotContain(c => c.Name == "Jane Smith");
    }

    [Fact]
    public async Task AddAsync_ShouldAddContact_WhenValidContact()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "New Contact",
            Email = "new@example.com",
            Phone = "987654321",
            Status = "Active",
            UserId = _testUser.Id
        };

        // Act
        var result = await _repository.AddAsync(contact);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        
        var savedContact = await _context.Contacts.FindAsync(result.Id);
        savedContact.Should().NotBeNull();
        savedContact!.Name.Should().Be("New Contact");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateContact_WhenValidContact()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "Original Name",
            Email = "original@example.com",
            Phone = "111111111",
            Status = "Active",
            UserId = _testUser.Id
        };
        
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        // Act
        contact.Name = "Updated Name";
        contact.Email = "updated@example.com";
        contact.Phone = "999999999";
        await _repository.UpdateAsync(contact);

        // Assert
        var updatedContact = await _context.Contacts.FindAsync(contact.Id);
        updatedContact.Should().NotBeNull();
        updatedContact!.Name.Should().Be("Updated Name");
        updatedContact.Email.Should().Be("updated@example.com");
        updatedContact.Phone.Should().Be("999999999");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "Contact to Delete",
            Email = "delete@example.com",
            Phone = "000000000",
            Status = "Active",
            UserId = _testUser.Id
        };
        
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();
        var contactId = contact.Id;

        // Act
        await _repository.DeleteAsync(contact);

        // Assert
        var deletedContact = await _context.Contacts.FindAsync(contactId);
        deletedContact.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllContacts()
    {
        // Arrange
        var contacts = new[]
        {
            new Contact { Name = "Contact A", Email = "a@test.com", Phone = "111", Status = "Active", UserId = _testUser.Id },
            new Contact { Name = "Contact B", Email = "b@test.com", Phone = "222", Status = "Inactive", UserId = _testUser.Id }
        };
        
        _context.Contacts.AddRange(contacts);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(c => c.Name == "Contact A");
        result.Should().Contain(c => c.Name == "Contact B");
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "Existing Contact",
            Email = "existing@example.com",
            Phone = "555555555",
            Status = "Active",
            UserId = _testUser.Id
        };
        
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.ExistsAsync(contact.Id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnFalse_WhenContactDoesNotExist()
    {
        // Act
        var result = await _repository.ExistsAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}