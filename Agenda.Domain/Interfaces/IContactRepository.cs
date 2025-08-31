using Agenda.Domain.Entities;

namespace Agenda.Domain.Interfaces;

public interface IContactRepository : IBaseRepository<Contact>
{
    Task<IEnumerable<Contact>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Contact>> GetFavoritesByUserIdAsync(int userId);
    Task<IEnumerable<Contact>> SearchContactsAsync(int userId, string searchTerm, int skip, int take, string orderBy = "Name", bool orderDesc = false);
    Task<int> GetContactsCountAsync(int userId, string? searchTerm = null);
}