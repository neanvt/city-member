using System;

namespace API.Models;

public class MemberOrganisation
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int OrganisationId { get; set; }
    public string? RegNo { get; set; }  // Organization-specific registration number for the member
    public string? OtherRegNo { get; set; }  // Organization-specific other registration number
    public string? YearOfRegistration { get; set; }  // Year member joined this organization
    public bool IsActive { get; set; } = true;
    public DateTime JoinedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    // Navigation properties
    public Member? Member { get; set; }
    public Organisation? Organisation { get; set; }
}