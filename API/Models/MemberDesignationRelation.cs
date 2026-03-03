using System;

namespace API.Models;

public class MemberDesignationRelation
{
    public int Id { get; set; }
    public int OrganisationId { get; set; }
    public int MemberId { get; set; }
    public int DesignationId { get; set; }
    public int SessionId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    // Navigation properties
    public Member? Member { get; set; }
    public Designation? Designation { get; set; }
    public Session? Session { get; set; }
}
