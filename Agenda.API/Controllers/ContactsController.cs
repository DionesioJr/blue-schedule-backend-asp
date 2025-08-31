using Agenda.Application.DTOs;
using Agenda.Domain.Entities;
using Agenda.Domain.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class ContactsController : BaseController
{
    private readonly IContactService _contactService;
    private readonly IMapper _mapper;

    public ContactsController(IContactService contactService, IMapper mapper)
    {
        _contactService = contactService;
        _mapper = mapper;
    }

    /// <summary>
    /// Listar contatos do usuário autenticado com pesquisa, ordenação e paginação
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetContacts([FromQuery] ContactSearchDto searchDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var skip = (searchDto.Page - 1) * searchDto.PageSize;
            
            var (contacts, total) = await _contactService.SearchContactsAsync(
                userId, 
                searchDto.SearchTerm, 
                skip, 
                searchDto.PageSize, 
                searchDto.OrderBy, 
                searchDto.OrderDesc);

            var contactsResponse = _mapper.Map<IEnumerable<ContactResponseDto>>(contacts);
            var totalPages = (int)Math.Ceiling((double)total / searchDto.PageSize);

            var response = new ContactSearchResponseDto
            {
                Data = contactsResponse,
                Total = total,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize,
                TotalPages = totalPages
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Obter contato específico por UUID
    /// </summary>
    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetContact(Guid uuid)
    {
        try
        {
            var userId = GetCurrentUserId();
            var contact = await _contactService.GetContactByUuidAsync(uuid, userId);

            if (contact == null)
                return NotFound(new { message = "Contato não encontrado" });

            var contactResponse = _mapper.Map<ContactResponseDto>(contact);
            return Ok(contactResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Criar novo contato
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateContact([FromBody] ContactCreateDto contactCreateDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var contact = _mapper.Map<Contact>(contactCreateDto);
            contact.UserId = userId;

            var createdContact = await _contactService.CreateContactAsync(contact);
            var contactResponse = _mapper.Map<ContactResponseDto>(createdContact);

            return CreatedAtAction(nameof(GetContact), new { uuid = createdContact.Uuid }, contactResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Atualizar contato existente
    /// </summary>
    [HttpPut("{uuid:guid}")]
    public async Task<IActionResult> UpdateContact(Guid uuid, [FromBody] ContactUpdateDto contactUpdateDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var existingContact = await _contactService.GetContactByUuidAsync(uuid, userId);

            if (existingContact == null)
                return NotFound(new { message = "Contato não encontrado" });

            _mapper.Map(contactUpdateDto, existingContact);
            await _contactService.UpdateContactAsync(existingContact);

            var contactResponse = _mapper.Map<ContactResponseDto>(existingContact);
            return Ok(contactResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Excluir contato (soft delete)
    /// </summary>
    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> DeleteContact(Guid uuid)
    {
        try
        {
            var userId = GetCurrentUserId();
            var contact = await _contactService.GetContactByUuidAsync(uuid, userId);

            if (contact == null)
                return NotFound(new { message = "Contato não encontrado" });

            await _contactService.DeleteContactAsync(contact.Id, userId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Marcar/desmarcar contato como favorito
    /// </summary>
    [HttpPatch("{uuid:guid}/favorite")]
    public async Task<IActionResult> ToggleFavorite(Guid uuid)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _contactService.ToggleFavoriteAsync(uuid, userId);
            return Ok(new { message = "Status de favorito alterado com sucesso" });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Ativar/desativar contato
    /// </summary>
    [HttpPatch("{uuid:guid}/status")]
    public async Task<IActionResult> ToggleStatus(Guid uuid)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _contactService.ToggleStatusAsync(uuid, userId);
            return Ok(new { message = "Status do contato alterado com sucesso" });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// Listar contatos favoritos do usuário
    /// </summary>
    [HttpGet("favorites")]
    public async Task<IActionResult> GetFavoriteContacts()
    {
        try
        {
            var userId = GetCurrentUserId();
            var favorites = await _contactService.GetFavoriteContactsByUserIdAsync(userId);
            var favoritesResponse = _mapper.Map<IEnumerable<ContactResponseDto>>(favorites);

            return Ok(favoritesResponse);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}