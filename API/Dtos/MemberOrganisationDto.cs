namespace API.DTOs;

public class MemberOrganisationDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int OrganisationId { get; set; }
    public string? RegNo { get; set; }
    public string? OtherRegNo { get; set; }
    public string? YearOfRegistration { get; set; }
    public bool IsActive { get; set; }
    public DateTime JoinedOn { get; set; }

    public MemberDto? Member { get; set; }
    public OrganisationDto? Organisation { get; set; }
}