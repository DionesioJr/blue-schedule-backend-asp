using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Agenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("userId")?.Value ?? 
                         User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedAccessException("Usuário não autenticado");
        }
        
        return userId;
    }

    protected Guid GetCurrentUserUuid()
    {
        var userUuidClaim = User.FindFirst("userUuid")?.Value;
        
        if (string.IsNullOrEmpty(userUuidClaim) || !Guid.TryParse(userUuidClaim, out Guid userUuid))
        {
            throw new UnauthorizedAccessException("Usuário não autenticado");
        }
        
        return userUuid;
    }

    protected string GetCurrentUserEmail()
    {
        return User.FindFirst("email")?.Value ?? 
               User.FindFirst(ClaimTypes.Email)?.Value ?? 
               throw new UnauthorizedAccessException("Email do usuário não encontrado");
    }

    protected string GetCurrentUserName()
    {
        return User.FindFirst("name")?.Value ?? 
               User.FindFirst(ClaimTypes.Name)?.Value ?? 
               throw new UnauthorizedAccessException("Nome do usuário não encontrado");
    }

    protected IActionResult HandleException(Exception ex)
    {
        return ex switch
        {
            ArgumentException => BadRequest(new { message = ex.Message }),
            InvalidOperationException => BadRequest(new { message = ex.Message }),
            UnauthorizedAccessException => Unauthorized(new { message = ex.Message }),
            KeyNotFoundException => NotFound(new { message = ex.Message }),
            _ => StatusCode(500, new { message = "Erro interno do servidor" })
        };
    }
}