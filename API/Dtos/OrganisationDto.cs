namespace API.DTOs;

public class OrganisationDto
{
    public int Id { get; set; }
    public string? RegistrationNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public byte[]? Logo { get; set; }
    public string? FBUrl { get; set; }
    public string? InstaUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}