using System;

namespace API.Models;

public class Organisation
{
    public int Id { get; set; }
    public string? RegistrationNumber { get; set; }
    public required string Name { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public Byte[]? Logo { get; set; }
    public string? FBUrl { get; set; }
    public string? InstaUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    // Navigation properties
    public ICollection<MemberOrganisation> MemberOrganisations { get; set; } = new List<MemberOrganisation>();
}
