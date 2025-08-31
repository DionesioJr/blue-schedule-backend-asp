using Agenda.Application.DTOs;
using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.API.Controllers;

[Route("api/[controller]")]
public class AuthController : BaseController
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthController(
        IAuthService authService, 
        IUserService userService, 
        IMapper mapper,
        IConfiguration configuration)
    {
        _authService = authService;
        _userService = userService;
        _mapper = mapper;
        _configuration = configuration;
    }

    /// <summary>
    /// Realizar login do usuário
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var (user, token) = await _authService.LoginAsync(loginDto.Email, loginDto.Password);
            
            if (user == null || token == null)
                return Unauthorized(new { message = "Email ou senha inválidos" });

            var userResponse = _mapper.Map<UserResponseDto>(user);
            var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"]!);
            
            var response = new LoginResponseDto
            {
                Token = token,
                User = userResponse,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Registrar novo usuário
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserCreateDto userCreateDto)
    {
        try
        {
            var user = _mapper.Map<User>(userCreateDto);
            var createdUser = await _authService.RegisterAsync(user, userCreateDto.Password);
            var userResponse = _mapper.Map<UserResponseDto>(createdUser);

            return CreatedAtAction(nameof(Register), new { id = createdUser.Uuid }, userResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Renovar token de acesso
    /// </summary>
    [HttpPost("refresh")]
    [Authorize]
    public async Task<IActionResult> RefreshToken()
    {
        try
        {
            var currentToken = Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            var newToken = await _authService.RefreshTokenAsync(currentToken);

            if (newToken == null)
                return Unauthorized(new { message = "Token inválido" });

            var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"]!);
            
            var response = new
            {
                Token = newToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Revogar token de acesso
    /// </summary>
    [HttpPost("revoke")]
    [Authorize]
    public async Task<IActionResult> RevokeToken()
    {
        try
        {
            var currentToken = Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            await _authService.RevokeTokenAsync(currentToken);

            return Ok(new { message = "Token revogado com sucesso" });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}