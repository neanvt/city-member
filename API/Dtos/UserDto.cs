namespace API.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public int UserTypeId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastActive { get; set; }

    public MemberDto? Member { get; set; }
    public UserTypeDto? UserType { get; set; }
}