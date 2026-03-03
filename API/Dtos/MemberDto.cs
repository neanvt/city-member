namespace API.DTOs;

public class MemberDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public string? SpouseName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? DateOfMarriage { get; set; }
    public DateOnly? SpouseDOB { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Pincode { get; set; }
    public string Occupation { get; set; } = string.Empty;
    public string? BusinessName { get; set; }
    public string? Type { get; set; }
    public string? Hobby { get; set; }
    public string? Skill { get; set; }
    public byte[]? MemberPhoto { get; set; }
    public byte[]? SpousePhoto { get; set; }
    public string? FBUrl { get; set; }
    public string? InstaUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? XUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}