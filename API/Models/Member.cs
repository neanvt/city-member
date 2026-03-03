using System;

namespace API.Models;

public class Member
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public required string LastName { get; set; }
    public required string Name { get; set; }
    public string? Gender { get; set; }
    public string? SpouseName { get; set; }
    public required string Email { get; set; }  // Made required and unique
    public required string Phone { get; set; }  // Made required and unique
    public required string WhatsApp { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? DateOfMarriage { get; set; }
    public DateOnly? SpouseDOB { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Pincode { get; set; }
    public required string Occupation { get; set; }
    public string? BusinessName { get; set; }
    public string? Type { get; set; }
    public string? Hobby { get; set; }
    public string? Skill { get; set; }
    public Byte[]? MemberPhoto { get; set; }
    public Byte[]? SpousePhoto { get; set; }
    public string? FBUrl { get; set; }
    public string? InstaUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? XUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    // Navigation properties
    public ICollection<Business> Businesses { get; set; } = new List<Business>();
    public User? User { get; set; }
    public ICollection<MemberOrganisation> MemberOrganisations { get; set; } = new List<MemberOrganisation>();

}
