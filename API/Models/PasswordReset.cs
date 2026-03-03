using System;

namespace API.Models;

public class PasswordReset
{
    public int Id { get; set; }
    public required int UserId { get; set; }
    public required string Token { get; set; }
    public required string Type { get; set; } // "OTP", "EMAIL_LINK"
    public string? OtpCode { get; set; }
    public bool IsUsed { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
}
