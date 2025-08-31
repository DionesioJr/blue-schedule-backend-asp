using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;

namespace Agenda.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> GetUserByUuidAsync(Guid uuid)
    {
        return await _userRepository.GetByUuidAsync(uuid);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _userRepository.GetByEmailAsync(email);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        if (await _userRepository.EmailExistsAsync(user.Email))
            throw new InvalidOperationException("Email já está em uso");

        return await _userRepository.AddAsync(user);
    }

    public async Task UpdateUserAsync(User user)
    {
        var existingUser = await _userRepository.GetByIdAsync(user.Id);
        if (existingUser == null)
            throw new ArgumentException("Usuário não encontrado");

        // Verificar se email já existe para outro usuário
        var userWithSameEmail = await _userRepository.GetByEmailAsync(user.Email);
        if (userWithSameEmail != null && userWithSameEmail.Id != user.Id)
            throw new InvalidOperationException("Email já está em uso por outro usuário");

        await _userRepository.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            throw new ArgumentException("Usuário não encontrado");

        // Soft delete - desativar usuário
        user.IsActive = false;
        await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _userRepository.EmailExistsAsync(email);
    }
}