using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DesignationController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DesignationController> _logger;

    public DesignationController(ApplicationDbContext context, ILogger<DesignationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DesignationDto>>> GetDesignations(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100;

            var query = _context.Designations.Where(d => d.IsActive);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(d =>
                    (d.Name != null && d.Name.Contains(search)) ||
                    (d.Description != null && d.Description.Contains(search)));
            }

            var totalCount = await query.CountAsync();
            var designations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DesignationDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Sequence = d.Sequence,
                    IsActive = d.IsActive,
                    CreatedOn = d.CreatedOn
                })
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(designations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving designations");
            return StatusCode(500, new { message = "An error occurred while retrieving designations" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DesignationDto>> GetDesignation(int id)
    {
        try
        {
            var designation = await _context.Designations.FindAsync(id);
            if (designation == null)
            {
                return NotFound(new { message = "Designation not found" });
            }

            return Ok(new DesignationDto
            {
                Id = designation.Id,
                Name = designation.Name,
                Description = designation.Description,
                Sequence = designation.Sequence,
                IsActive = designation.IsActive,
                CreatedOn = designation.CreatedOn
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving designation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the designation" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<DesignationDto>> CreateDesignation([FromBody] DesignationDto designationDto)
    {
        try
        {
            var existingDesignation = await _context.Designations
                .FirstOrDefaultAsync(d => d.Name == designationDto.Name);

            if (existingDesignation != null)
            {
                return BadRequest(new { message = "Designation with this name already exists" });
            }

            var designation = new Designation
            {
                Name = designationDto.Name,
                Description = designationDto.Description,
                Sequence = designationDto.Sequence,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? "System"
            };

            _context.Designations.Add(designation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDesignation), new { id = designation.Id }, new DesignationDto
            {
                Id = designation.Id,
                Name = designation.Name,
                Description = designation.Description,
                Sequence = designation.Sequence,
                IsActive = designation.IsActive,
                CreatedOn = designation.CreatedOn
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating designation");
            return StatusCode(500, new { message = "An error occurred while creating the designation" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDesignation(int id, [FromBody] DesignationDto designationDto)
    {
        try
        {
            var designation = await _context.Designations.FindAsync(id);
            if (designation == null)
            {
                return NotFound(new { message = "Designation not found" });
            }

            var conflictingDesignation = await _context.Designations
                .FirstOrDefaultAsync(d => d.Id != id && d.Name == designationDto.Name);

            if (conflictingDesignation != null)
            {
                return BadRequest(new { message = "Another designation with this name already exists" });
            }

            designation.Name = designationDto.Name;
            designation.Description = designationDto.Description;
            designation.Sequence = designationDto.Sequence;
            designation.IsActive = designationDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating designation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the designation" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDesignation(int id)
    {
        try
        {
            var designation = await _context.Designations.FindAsync(id);
            if (designation == null)
            {
                return NotFound(new { message = "Designation not found" });
            }

            designation.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting designation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the designation" });
        }
    }
}