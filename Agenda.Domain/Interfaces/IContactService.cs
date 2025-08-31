using Agenda.Domain.Entities;

namespace Agenda.Domain.Interfaces;

public interface IContactService
{
    Task<Contact?> GetContactByIdAsync(int id);
    Task<Contact?> GetContactByUuidAsync(Guid uuid, int userId);
    Task<IEnumerable<Contact>> GetContactsByUserIdAsync(int userId);
    Task<IEnumerable<Contact>> GetFavoriteContactsByUserIdAsync(int userId);
    Task<(IEnumerable<Contact> contacts, int total)> SearchContactsAsync(int userId, string? searchTerm, int skip, int take, string orderBy = "Name", bool orderDesc = false);
    Task<Contact> CreateContactAsync(Contact contact);
    Task UpdateContactAsync(Contact contact);
    Task DeleteContactAsync(int id, int userId);
    Task ToggleFavoriteAsync(Guid uuid, int userId);
    Task ToggleStatusAsync(Guid uuid, int userId);
}