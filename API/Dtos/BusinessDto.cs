namespace API.DTOs;

public class BusinessDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string AboutBusiness { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Pincode { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? FBUrl { get; set; }
    public string? InstaUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? XUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public byte[]? Logo { get; set; }
    public byte[]? Photo1 { get; set; }
    public byte[]? Photo2 { get; set; }
    public byte[]? Photo3 { get; set; }
    public byte[]? Photo4 { get; set; }
    public byte[]? Photo5 { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}