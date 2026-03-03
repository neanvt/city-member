using System;

namespace API.Models;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Username { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public int MemberId { get; set; }  // Links to Member who can be in multiple organizations
    public required int UserTypeId { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; } = false;
    public bool IsUsingAutoPassword { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime LastActive { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    // Navigation properties
    public Member? Member { get; set; }  // User is linked to one Member who can be in multiple Organizations
    public UserType? UserType { get; set; }
}
