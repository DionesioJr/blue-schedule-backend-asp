namespace Agenda.Application.DTOs;

public class ContactCreateDto
{
    public string? Photo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Favorite { get; set; } = false;
}

public class ContactUpdateDto
{
    public string? Photo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Favorite { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ContactResponseDto
{
    public Guid Uuid { get; set; }
    public string? Photo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Favorite { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class ContactSearchDto
{
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string OrderBy { get; set; } = "Name";
    public bool OrderDesc { get; set; } = false;
}

public class ContactSearchResponseDto
{
    public IEnumerable<ContactResponseDto> Data { get; set; } = new List<ContactResponseDto>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}