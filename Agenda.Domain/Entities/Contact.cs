namespace Agenda.Domain.Entities;

public class Contact : BaseEntity
{
    public int UserId { get; set; }
    public string? Photo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Favorite { get; set; } = false;
    public string Status { get; set; } = "Active";
    
    // Navigation property
    public virtual User User { get; set; } = null!;
}