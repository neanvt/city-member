using API.Data;
using API.DTOs;
using API.DTOs.Auth;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IPasswordService _passwordService;
    private readonly IWhatsAppService _whatsAppService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        ApplicationDbContext context,
        IJwtService jwtService,
        IPasswordService passwordService,
        IWhatsAppService whatsAppService,
        ILogger<AuthController> logger)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordService = passwordService;
        _whatsAppService = whatsAppService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            // Find user by username
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var user = await _context.Users
                .Include(u => u.Member)
                    .ThenInclude(m => m.MemberOrganisations)
                        .ThenInclude(mo => mo.Organisation)
                .Include(u => u.UserType)
                .FirstOrDefaultAsync(u => u.Username == request.Username);
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            if (user == null)
            {
                return BadRequest(new { message = "Invalid credentials" });
            }

            // Verify password
            if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
            {
                return BadRequest(new { message = "Invalid credentials" });
            }

            if (!user.IsActive)
            {
                return BadRequest(new { message = "Account is deactivated" });
            }

            // Get user's organizations
            var organisations = user.Member?.MemberOrganisations?
                .Where(mo => mo.IsActive)
                .Select(mo => mo.Organisation!)
                .Where(o => o.IsActive)
                .ToList() ?? new List<Organisation>();

            // Generate JWT token
            var token = _jwtService.GenerateToken(user, organisations);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Update last active
            user.LastActive = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var response = new LoginResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60), // Default 1 hour
                User = MapToUserDto(user),
                Organizations = organisations.Select(MapToOrganisationDto).ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for username: {Username}", request.Username);
            return StatusCode(500, new { message = "An error occurred during login" });
        }
    }

    [HttpPost("request-otp")]
    public async Task<IActionResult> RequestOtp([FromBody] OtpRequestDto request)
    {
        try
        {
            // Generate and store OTP
            var otpCode = await _whatsAppService.GenerateAndStoreOtpAsync(request.WhatsAppNumber);

            // Send OTP via WhatsApp
            var sent = await _whatsAppService.SendOtpAsync(request.WhatsAppNumber, otpCode);

            if (!sent)
            {
                return BadRequest(new { message = "Failed to send OTP" });
            }

            return Ok(new { message = "OTP sent successfully", expiresIn = 5 }); // 5 minutes
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OTP request failed for number: {PhoneNumber}", request.WhatsAppNumber);
            return StatusCode(500, new { message = "An error occurred while sending OTP" });
        }
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationDto request)
    {
        try
        {
            // Verify OTP
            var isValid = await _whatsAppService.VerifyOtpAsync(request.WhatsAppNumber, request.OtpCode);

            if (!isValid)
            {
                return BadRequest(new { message = "Invalid or expired OTP" });
            }

            // Find user by WhatsApp number
            var member = await _context.Members
                .Include(m => m.MemberOrganisations)
                    .ThenInclude(mo => mo.Organisation)
                .FirstOrDefaultAsync(m => m.WhatsApp == request.WhatsAppNumber);

            if (member == null)
            {
                return BadRequest(new { message = "Member not found" });
            }

            var user = await _context.Users
                .Include(u => u.UserType)
                .FirstOrDefaultAsync(u => u.MemberId == member.Id);

            if (user == null)
            {
                return BadRequest(new { message = "User not found" });
            }

            if (!user.IsActive)
            {
                return BadRequest(new { message = "Account is deactivated" });
            }

            // Get user's organizations
            var organisations = member.MemberOrganisations
                .Where(mo => mo.IsActive)
                .Select(mo => mo.Organisation!)
                .Where(o => o.IsActive)
                .ToList();

            // Generate JWT token
            var token = _jwtService.GenerateToken(user, organisations);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Update last active
            user.LastActive = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var response = new LoginResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                User = MapToUserDto(user),
                Organizations = organisations.Select(MapToOrganisationDto).ToList()
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OTP verification failed for number: {PhoneNumber}", request.WhatsAppNumber);
            return StatusCode(500, new { message = "An error occurred during OTP verification" });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        try
        {
            // Check if username already exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (existingUser != null)
            {
                return BadRequest(new { message = "Username already exists" });
            }

            // Check if member exists
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == request.MemberId);

            if (member == null)
            {
                return BadRequest(new { message = "Member not found" });
            }

            // Check if member already has a user
            var existingMemberUser = await _context.Users
                .FirstOrDefaultAsync(u => u.MemberId == request.MemberId);

            if (existingMemberUser != null)
            {
                return BadRequest(new { message = "Member already has a user account" });
            }

            // Hash password
            var hashedPassword = _passwordService.HashPassword(request.Password, out var salt);

            // Create new user
            var user = new User
            {
                Name = request.Name,
                Username = request.Username,
                Phone = request.Phone,
                Email = request.Email,
                MemberId = request.MemberId,
                UserTypeId = request.UserTypeId,
                PasswordHash = hashedPassword,
                PasswordSalt = salt,
                MustChangePassword = false,
                IsUsingAutoPassword = false,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully", userId = user.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration failed for username: {Username}", request.Username);
            return StatusCode(500, new { message = "An error occurred during registration" });
        }
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Username = user.Username,
            Phone = user.Phone,
            Email = user.Email,
            MemberId = user.MemberId,
            UserTypeId = user.UserTypeId,
            IsActive = user.IsActive,
            CreatedOn = user.CreatedOn,
            LastActive = user.LastActive,
            UserType = user.UserType != null ? new UserTypeDto
            {
                Id = user.UserType.Id,
                Name = user.UserType.Name,
                Description = user.UserType.Description,
                IsActive = user.UserType.IsActive,
                CreatedOn = user.UserType.CreatedOn
            } : null
        };
    }

    private static OrganisationDto MapToOrganisationDto(Organisation org)
    {
        return new OrganisationDto
        {
            Id = org.Id,
            RegistrationNumber = org.RegistrationNumber,
            Name = org.Name,
            Address = org.Address,
            City = org.City,
            State = org.State,
            Country = org.Country,
            Pincode = org.Pincode,
            Phone = org.Phone,
            Email = org.Email,
            WebsiteUrl = org.WebsiteUrl,
            Logo = org.Logo,
            FBUrl = org.FBUrl,
            InstaUrl = org.InstaUrl,
            YouTubeUrl = org.YouTubeUrl,
            IsActive = org.IsActive,
            CreatedOn = org.CreatedOn
        };
    }
}