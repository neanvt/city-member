using System;

namespace API.Models;

public class Business
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int MemberId { get; set; }
    public required string AboutBusiness { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Pincode { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public required string Phone { get; set; }
    public string? Email { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? FBUrl { get; set; }
    public string? InstaUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? XUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public Byte[]? Logo { get; set; }
    public Byte[]? Photo1 { get; set; }
    public Byte[]? Photo2 { get; set; }
    public Byte[]? Photo3 { get; set; }
    public Byte[]? Photo4 { get; set; }
    public Byte[]? Photo5 { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    // Navigation property
    public Member? Member { get; set; }
}
