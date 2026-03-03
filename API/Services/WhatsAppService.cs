using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public interface IWhatsAppService
{
    Task<bool> SendOtpAsync(string phoneNumber, string otpCode);
    Task<string> GenerateAndStoreOtpAsync(string phoneNumber);
    Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode);
}

public class WhatsAppService : IWhatsAppService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<WhatsAppService> _logger;
    private readonly IConfiguration _configuration;

    public WhatsAppService(
        ApplicationDbContext context,
        ILogger<WhatsAppService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<bool> SendOtpAsync(string phoneNumber, string otpCode)
    {
        try
        {
            // In a real implementation, you would integrate with WhatsApp Business API
            // For now, we'll simulate the sending and log the OTP

            var whatsAppConfig = _configuration.GetSection("WhatsApp");
            var senderNumber = whatsAppConfig["SenderNumber"];

            _logger.LogInformation($"Sending OTP {otpCode} to {phoneNumber} from {senderNumber}");

            // Simulate WhatsApp message sending
            // In production, you would use WhatsApp Business API:
            // - Facebook Graph API
            // - Twilio WhatsApp API
            // - Other third-party services

            var message = $"Your City Member verification code is: {otpCode}. This code will expire in 5 minutes.";

            // Simulate API call delay
            await Task.Delay(500);

            _logger.LogInformation($"OTP sent successfully to {phoneNumber}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send OTP to {phoneNumber}");
            return false;
        }
    }

    public async Task<string> GenerateAndStoreOtpAsync(string phoneNumber)
    {
        // Generate 6-digit OTP
        var random = new Random();
        var otpCode = random.Next(100000, 999999).ToString();

        // Find user by phone number (WhatsApp number)
        var member = await _context.Members
            .FirstOrDefaultAsync(m => m.WhatsApp == phoneNumber);

        if (member == null)
        {
            throw new InvalidOperationException("Member not found with this WhatsApp number");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.MemberId == member.Id);

        if (user == null)
        {
            throw new InvalidOperationException("User not found for this member");
        }

        // Store OTP in PasswordReset table
        var passwordReset = new PasswordReset
        {
            UserId = user.Id,
            Token = Guid.NewGuid().ToString(),
            Type = "OTP",
            OtpCode = otpCode,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5), // OTP expires in 5 minutes
            IsUsed = false
        };

        // Remove any existing unused OTPs for this user
        var existingOtps = await _context.PasswordResets
            .Where(pr => pr.UserId == user.Id && pr.Type == "OTP" && !pr.IsUsed)
            .ToListAsync();

        _context.PasswordResets.RemoveRange(existingOtps);
        _context.PasswordResets.Add(passwordReset);

        await _context.SaveChangesAsync();

        return otpCode;
    }

    public async Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode)
    {
        try
        {
            // Find member by WhatsApp number
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.WhatsApp == phoneNumber);

            if (member == null)
            {
                return false;
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.MemberId == member.Id);

            if (user == null)
            {
                return false;
            }

            // Find valid OTP
            var passwordReset = await _context.PasswordResets
                .FirstOrDefaultAsync(pr =>
                    pr.UserId == user.Id &&
                    pr.Type == "OTP" &&
                    pr.OtpCode == otpCode &&
                    !pr.IsUsed &&
                    pr.ExpiresAt > DateTime.UtcNow);

            if (passwordReset == null)
            {
                return false;
            }

            // Mark OTP as used
            passwordReset.IsUsed = true;
            passwordReset.UsedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to verify OTP for {phoneNumber}");
            return false;
        }
    }
}