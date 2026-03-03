using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserController> _logger;

    public UserController(ApplicationDbContext context, ILogger<UserController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100;

            var query = _context.Users
                .Include(u => u.Member)
                .Include(u => u.UserType)
                .Where(u => u.IsActive);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u =>
                    (u.Name != null && u.Name.Contains(search)) ||
                    (u.Username != null && u.Username.Contains(search)) ||
                    (u.Email != null && u.Email.Contains(search)) ||
                    (u.Phone != null && u.Phone.Contains(search)));
            }

            var totalCount = await query.CountAsync();
            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => MapToUserDto(u))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(500, new { message = "An error occurred while retrieving users" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.Member)
                .Include(u => u.UserType)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(MapToUserDto(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the user" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] UserDto userDto)
    {
        try
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == userDto.Username);

            if (existingUser != null)
            {
                return BadRequest(new { message = "User with this username already exists" });
            }

            var user = new User
            {
                Name = userDto.Name,
                Username = userDto.Username,
                Phone = userDto.Phone,
                Email = userDto.Email,
                MemberId = userDto.MemberId,
                UserTypeId = userDto.UserTypeId,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? "System"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, MapToUserDto(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return StatusCode(500, new { message = "An error occurred while creating the user" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto userDto)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var conflictingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id != id && u.Username == userDto.Username);

            if (conflictingUser != null)
            {
                return BadRequest(new { message = "Another user with this username already exists" });
            }

            user.Name = userDto.Name;
            user.Username = userDto.Username;
            user.Phone = userDto.Phone;
            user.Email = userDto.Email;
            user.MemberId = userDto.MemberId;
            user.UserTypeId = userDto.UserTypeId;
            user.IsActive = userDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the user" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the user" });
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
            Member = user.Member != null ? new MemberDto { Id = user.Member.Id, Name = user.Member.Name } : null,
            UserType = user.UserType != null ? new UserTypeDto { Id = user.UserType.Id, Name = user.UserType.Name } : null
        };
    }
}