using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using Agenda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Repositories;

public class ContactRepository : BaseRepository<Contact>, IContactRepository
{
    public ContactRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Contact>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(c => c.UserId == userId && c.Status == "Active")
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Contact>> GetFavoritesByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(c => c.UserId == userId && c.Favorite && c.Status == "Active")
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Contact>> SearchContactsAsync(int userId, string searchTerm, int skip, int take, string orderBy = "Name", bool orderDesc = false)
    {
        var query = _dbSet.Where(c => c.UserId == userId && c.Status == "Active");

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(c => 
                c.Name.ToLower().Contains(lowerSearchTerm) ||
                c.Email.ToLower().Contains(lowerSearchTerm) ||
                c.Phone.Contains(lowerSearchTerm));
        }

        // Apply ordering
        query = orderBy.ToLower() switch
        {
            "email" => orderDesc ? query.OrderByDescending(c => c.Email) : query.OrderBy(c => c.Email),
            "phone" => orderDesc ? query.OrderByDescending(c => c.Phone) : query.OrderBy(c => c.Phone),
            "createdat" => orderDesc ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
            _ => orderDesc ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name)
        };

        return await query
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<int> GetContactsCountAsync(int userId, string? searchTerm = null)
    {
        var query = _dbSet.Where(c => c.UserId == userId && c.Status == "Active");

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(c => 
                c.Name.ToLower().Contains(lowerSearchTerm) ||
                c.Email.ToLower().Contains(lowerSearchTerm) ||
                c.Phone.Contains(lowerSearchTerm));
        }

        return await query.CountAsync();
    }
}