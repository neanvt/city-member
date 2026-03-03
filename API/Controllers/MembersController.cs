using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MembersController> _logger;

    public MembersController(ApplicationDbContext context, ILogger<MembersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetMembers(
        [FromQuery] int? organizationId = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            // Validate pagination parameters
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100; // Limit maximum page size

            var query = _context.Members
                .Include(m => m.MemberOrganisations)
                    .ThenInclude(mo => mo.Organisation)
                .Where(m => m.IsActive); // Apply IsActive filter first

            // Filter by organization if specified
            if (organizationId.HasValue)
            {
                query = query.Where(m => m.MemberOrganisations.Any(mo => mo.OrganisationId == organizationId.Value && mo.IsActive));
            }

            // Search filter
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m =>
                    (m.Name != null && m.Name.Contains(search)) ||
                    (m.Email != null && m.Email.Contains(search)) ||
                    (m.Phone != null && m.Phone.Contains(search)) ||
                    (m.BusinessName != null && m.BusinessName.Contains(search)));
            }

            // Apply pagination
            var totalCount = await query.CountAsync(); // Count after all filters including IsActive
            var members = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => MapToMemberDto(m))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(members);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving members");
            return StatusCode(500, new { message = "An error occurred while retrieving members" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberDto>> GetMember(int id)
    {
        try
        {
            var member = await _context.Members
                .Include(m => m.MemberOrganisations)
                    .ThenInclude(mo => mo.Organisation)
                .Include(m => m.Businesses)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
            {
                return NotFound(new { message = "Member not found" });
            }

            return Ok(MapToMemberDto(member));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving member {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the member" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> CreateMember([FromBody] MemberDto memberDto)
    {
        try
        {
            // Check if email or phone already exists
            var existingMember = await _context.Members
                .FirstOrDefaultAsync(m => m.Email == memberDto.Email || m.Phone == memberDto.Phone);

            if (existingMember != null)
            {
                return BadRequest(new { message = "Member with this email or phone already exists" });
            }

            var member = new Member
            {
                FirstName = memberDto.FirstName,
                MiddleName = memberDto.MiddleName,
                LastName = memberDto.LastName,
                Name = memberDto.Name,
                Gender = memberDto.Gender,
                SpouseName = memberDto.SpouseName,
                Email = memberDto.Email,
                Phone = memberDto.Phone,
                WhatsApp = memberDto.WhatsApp,
                DateOfBirth = memberDto.DateOfBirth,
                DateOfMarriage = memberDto.DateOfMarriage,
                SpouseDOB = memberDto.SpouseDOB,
                Address = memberDto.Address,
                City = memberDto.City,
                State = memberDto.State,
                Country = memberDto.Country,
                Pincode = memberDto.Pincode,
                Occupation = memberDto.Occupation,
                BusinessName = memberDto.BusinessName,
                Type = memberDto.Type,
                Hobby = memberDto.Hobby,
                Skill = memberDto.Skill,
                MemberPhoto = memberDto.MemberPhoto,
                SpousePhoto = memberDto.SpousePhoto,
                FBUrl = memberDto.FBUrl,
                InstaUrl = memberDto.InstaUrl,
                LinkedInUrl = memberDto.LinkedInUrl,
                XUrl = memberDto.XUrl,
                CreatedBy = User.Identity?.Name ?? "System",
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMember), new { id = member.Id }, MapToMemberDto(member));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating member");
            return StatusCode(500, new { message = "An error occurred while creating the member" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMember(int id, [FromBody] MemberDto memberDto)
    {
        try
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound(new { message = "Member not found" });
            }

            // Check if email or phone conflicts with another member
            var conflictingMember = await _context.Members
                .FirstOrDefaultAsync(m => m.Id != id && (m.Email == memberDto.Email || m.Phone == memberDto.Phone));

            if (conflictingMember != null)
            {
                return BadRequest(new { message = "Another member with this email or phone already exists" });
            }

            // Update member properties
            member.FirstName = memberDto.FirstName;
            member.MiddleName = memberDto.MiddleName;
            member.LastName = memberDto.LastName;
            member.Name = memberDto.Name;
            member.Gender = memberDto.Gender;
            member.SpouseName = memberDto.SpouseName;
            member.Email = memberDto.Email;
            member.Phone = memberDto.Phone;
            member.WhatsApp = memberDto.WhatsApp;
            member.DateOfBirth = memberDto.DateOfBirth;
            member.DateOfMarriage = memberDto.DateOfMarriage;
            member.SpouseDOB = memberDto.SpouseDOB;
            member.Address = memberDto.Address;
            member.City = memberDto.City;
            member.State = memberDto.State;
            member.Country = memberDto.Country;
            member.Pincode = memberDto.Pincode;
            member.Occupation = memberDto.Occupation;
            member.BusinessName = memberDto.BusinessName;
            member.Type = memberDto.Type;
            member.Hobby = memberDto.Hobby;
            member.Skill = memberDto.Skill;
            member.FBUrl = memberDto.FBUrl;
            member.InstaUrl = memberDto.InstaUrl;
            member.LinkedInUrl = memberDto.LinkedInUrl;
            member.XUrl = memberDto.XUrl;
            member.IsActive = memberDto.IsActive;

            // Update photos only if provided
            if (memberDto.MemberPhoto != null)
                member.MemberPhoto = memberDto.MemberPhoto;
            if (memberDto.SpousePhoto != null)
                member.SpousePhoto = memberDto.SpousePhoto;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the member" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        try
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound(new { message = "Member not found" });
            }

            // Soft delete
            member.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting member {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the member" });
        }
    }

    private static MemberDto MapToMemberDto(Member member)
    {
        return new MemberDto
        {
            Id = member.Id,
            FirstName = member.FirstName,
            MiddleName = member.MiddleName,
            LastName = member.LastName,
            Name = member.Name,
            Gender = member.Gender,
            SpouseName = member.SpouseName,
            Email = member.Email,
            Phone = member.Phone,
            WhatsApp = member.WhatsApp,
            DateOfBirth = member.DateOfBirth,
            DateOfMarriage = member.DateOfMarriage,
            SpouseDOB = member.SpouseDOB,
            Address = member.Address,
            City = member.City,
            State = member.State,
            Country = member.Country,
            Pincode = member.Pincode,
            Occupation = member.Occupation,
            BusinessName = member.BusinessName,
            Type = member.Type,
            Hobby = member.Hobby,
            Skill = member.Skill,
            MemberPhoto = member.MemberPhoto,
            SpousePhoto = member.SpousePhoto,
            FBUrl = member.FBUrl,
            InstaUrl = member.InstaUrl,
            LinkedInUrl = member.LinkedInUrl,
            XUrl = member.XUrl,
            IsActive = member.IsActive,
            CreatedOn = member.CreatedOn
        };
    }
}