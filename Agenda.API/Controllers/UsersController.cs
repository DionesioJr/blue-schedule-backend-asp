using Agenda.Application.DTOs;
using Agenda.Domain.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class UsersController : BaseController
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;
    private readonly IMapper _mapper;

    public UsersController(IUserService userService, IAuthService authService, IMapper mapper)
    {
        _userService = userService;
        _authService = authService;
        _mapper = mapper;
    }

    /// <summary>
    /// Obter perfil do usuário autenticado
    /// </summary>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = GetCurrentUserId();
            var user = await _userService.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "Usuário não encontrado" });

            var userResponse = _mapper.Map<UserResponseDto>(user);
            return Ok(userResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Obter usuário por UUID
    /// </summary>
    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetUser(Guid uuid)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var user = await _userService.GetUserByUuidAsync(uuid);

            if (user == null)
                return NotFound(new { message = "Usuário não encontrado" });

            // Verificar se é o próprio usuário
            if (user.Id != currentUserId)
                return Forbid();

            var userResponse = _mapper.Map<UserResponseDto>(user);
            return Ok(userResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Atualizar perfil do usuário autenticado
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UserUpdateDto userUpdateDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var existingUser = await _userService.GetUserByIdAsync(userId);

            if (existingUser == null)
                return NotFound(new { message = "Usuário não encontrado" });

            _mapper.Map(userUpdateDto, existingUser);
            await _userService.UpdateUserAsync(existingUser);

            var userResponse = _mapper.Map<UserResponseDto>(existingUser);
            return Ok(userResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Alterar senha do usuário autenticado
    /// </summary>
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        try
        {
            if (changePasswordDto.NewPassword != changePasswordDto.ConfirmNewPassword)
                return BadRequest(new { message = "Nova senha e confirmação não correspondem" });
                
            var userId = GetCurrentUserId();
            var result = await _authService.ChangePasswordAsync(
                userId, 
                changePasswordDto.CurrentPassword, 
                changePasswordDto.NewPassword);
                
            if (!result)
                return BadRequest(new { message = "Senha atual incorreta" });
                
            return Ok(new { message = "Senha alterada com sucesso" });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Desativar conta do usuário autenticado
    /// </summary>
    [HttpDelete("profile")]
    public async Task<IActionResult> DeactivateAccount()
    {
        try
        {
            var userId = GetCurrentUserId();
            await _userService.DeleteUserAsync(userId);
            return Ok(new { message = "Conta desativada com sucesso" });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}