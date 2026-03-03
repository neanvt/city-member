namespace API.DTOs;

public class MemberDesignationRelationDto
{
    public int Id { get; set; }
    public int OrganisationId { get; set; }
    public int MemberId { get; set; }
    public int DesignationId { get; set; }
    public int SessionId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }

    public MemberDto? Member { get; set; }
    public DesignationDto? Designation { get; set; }
    public SessionDto? Session { get; set; }
    public OrganisationDto? Organisation { get; set; }
}