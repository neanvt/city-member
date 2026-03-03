using System.ComponentModel.DataAnnotations;

namespace API.DTOs.Auth;

public class OtpRequestDto
{
    [Required]
    public string WhatsAppNumber { get; set; } = string.Empty;
}

public class OtpVerificationDto
{
    [Required]
    public string WhatsAppNumber { get; set; } = string.Empty;

    [Required]
    public string OtpCode { get; set; } = string.Empty;
}

public class RegisterDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public int MemberId { get; set; }

    [Required]
    public int UserTypeId { get; set; }
}