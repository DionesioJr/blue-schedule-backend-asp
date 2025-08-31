using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;

namespace Agenda.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _contactRepository;
    private readonly IUserRepository _userRepository;

    public ContactService(IContactRepository contactRepository, IUserRepository userRepository)
    {
        _contactRepository = contactRepository;
        _userRepository = userRepository;
    }

    public async Task<Contact?> GetContactByIdAsync(int id)
    {
        return await _contactRepository.GetByIdAsync(id);
    }

    public async Task<Contact?> GetContactByUuidAsync(Guid uuid, int userId)
    {
        var contact = await _contactRepository.GetByUuidAsync(uuid);
        
        // Verificar se o contato pertence ao usuário
        if (contact == null || contact.UserId != userId)
            return null;

        return contact;
    }

    public async Task<IEnumerable<Contact>> GetContactsByUserIdAsync(int userId)
    {
        return await _contactRepository.GetByUserIdAsync(userId);
    }

    public async Task<IEnumerable<Contact>> GetFavoriteContactsByUserIdAsync(int userId)
    {
        return await _contactRepository.GetFavoritesByUserIdAsync(userId);
    }

    public async Task<(IEnumerable<Contact> contacts, int total)> SearchContactsAsync(
        int userId, string? searchTerm, int skip, int take, string orderBy = "Name", bool orderDesc = false)
    {
        var contacts = await _contactRepository.SearchContactsAsync(userId, searchTerm ?? string.Empty, skip, take, orderBy, orderDesc);
        var total = await _contactRepository.GetContactsCountAsync(userId, searchTerm);
        
        return (contacts, total);
    }

    public async Task<Contact> CreateContactAsync(Contact contact)
    {
        // Verificar se o usuário existe
        var userExists = await _userRepository.ExistsAsync(contact.UserId);
        if (!userExists)
            throw new ArgumentException("Usuário não encontrado");

        return await _contactRepository.AddAsync(contact);
    }

    public async Task UpdateContactAsync(Contact contact)
    {
        var existingContact = await _contactRepository.GetByIdAsync(contact.Id);
        if (existingContact == null)
            throw new ArgumentException("Contato não encontrado");

        // Verificar se o contato pertence ao usuário
        if (existingContact.UserId != contact.UserId)
            throw new UnauthorizedAccessException("Você não tem permissão para atualizar este contato");

        await _contactRepository.UpdateAsync(contact);
    }

    public async Task DeleteContactAsync(int id, int userId)
    {
        var contact = await _contactRepository.GetByIdAsync(id);
        if (contact == null)
            throw new ArgumentException("Contato não encontrado");

        // Verificar se o contato pertence ao usuário
        if (contact.UserId != userId)
            throw new UnauthorizedAccessException("Você não tem permissão para excluir este contato");

        // Soft delete - marcar como inativo
        contact.Status = "Inactive";
        await _contactRepository.UpdateAsync(contact);
    }

    public async Task ToggleFavoriteAsync(Guid uuid, int userId)
    {
        var contact = await GetContactByUuidAsync(uuid, userId);
        if (contact == null)
            throw new ArgumentException("Contato não encontrado");

        contact.Favorite = !contact.Favorite;
        await _contactRepository.UpdateAsync(contact);
    }

    public async Task ToggleStatusAsync(Guid uuid, int userId)
    {
        var contact = await GetContactByUuidAsync(uuid, userId);
        if (contact == null)
            throw new ArgumentException("Contato não encontrado");

        contact.Status = contact.Status == "Active" ? "Inactive" : "Active";
        await _contactRepository.UpdateAsync(contact);
    }
}