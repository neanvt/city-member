using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserTypeController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserTypeController> _logger;

    public UserTypeController(ApplicationDbContext context, ILogger<UserTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserTypeDto>>> GetUserTypes(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100;

            var query = _context.UserTypes.Where(ut => ut.IsActive);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(ut =>
                    (ut.Name != null && ut.Name.Contains(search)) ||
                    (ut.Description != null && ut.Description.Contains(search)));
            }

            var totalCount = await query.CountAsync();
            var userTypes = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ut => new UserTypeDto
                {
                    Id = ut.Id,
                    Name = ut.Name,
                    Description = ut.Description,
                    IsActive = ut.IsActive,
                    CreatedOn = ut.CreatedOn
                })
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(userTypes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user types");
            return StatusCode(500, new { message = "An error occurred while retrieving user types" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserTypeDto>> GetUserType(int id)
    {
        try
        {
            var userType = await _context.UserTypes.FindAsync(id);
            if (userType == null)
            {
                return NotFound(new { message = "User type not found" });
            }

            return Ok(new UserTypeDto
            {
                Id = userType.Id,
                Name = userType.Name,
                Description = userType.Description,
                IsActive = userType.IsActive,
                CreatedOn = userType.CreatedOn
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user type {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the user type" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<UserTypeDto>> CreateUserType([FromBody] UserTypeDto userTypeDto)
    {
        try
        {
            var existingUserType = await _context.UserTypes
                .FirstOrDefaultAsync(ut => ut.Name == userTypeDto.Name);

            if (existingUserType != null)
            {
                return BadRequest(new { message = "User type with this name already exists" });
            }

            var userType = new UserType
            {
                Name = userTypeDto.Name,
                Description = userTypeDto.Description,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? "System"
            };

            _context.UserTypes.Add(userType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserType), new { id = userType.Id }, new UserTypeDto
            {
                Id = userType.Id,
                Name = userType.Name,
                Description = userType.Description,
                IsActive = userType.IsActive,
                CreatedOn = userType.CreatedOn
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user type");
            return StatusCode(500, new { message = "An error occurred while creating the user type" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUserType(int id, [FromBody] UserTypeDto userTypeDto)
    {
        try
        {
            var userType = await _context.UserTypes.FindAsync(id);
            if (userType == null)
            {
                return NotFound(new { message = "User type not found" });
            }

            var conflictingUserType = await _context.UserTypes
                .FirstOrDefaultAsync(ut => ut.Id != id && ut.Name == userTypeDto.Name);

            if (conflictingUserType != null)
            {
                return BadRequest(new { message = "Another user type with this name already exists" });
            }

            userType.Name = userTypeDto.Name;
            userType.Description = userTypeDto.Description;
            userType.IsActive = userTypeDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user type {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the user type" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUserType(int id)
    {
        try
        {
            var userType = await _context.UserTypes.FindAsync(id);
            if (userType == null)
            {
                return NotFound(new { message = "User type not found" });
            }

            userType.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user type {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the user type" });
        }
    }
}