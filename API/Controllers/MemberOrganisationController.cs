using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MemberOrganisationController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MemberOrganisationController> _logger;

    public MemberOrganisationController(ApplicationDbContext context, ILogger<MemberOrganisationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberOrganisationDto>>> GetMemberOrganisations(
        [FromQuery] int? memberId = null,
        [FromQuery] int? organisationId = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100;

            var query = _context.MemberOrganisations
                .Include(mo => mo.Member)
                .Include(mo => mo.Organisation)
                .Where(mo => mo.IsActive);

            if (memberId.HasValue)
            {
                query = query.Where(mo => mo.MemberId == memberId.Value);
            }

            if (organisationId.HasValue)
            {
                query = query.Where(mo => mo.OrganisationId == organisationId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(mo =>
                    (mo.RegNo != null && mo.RegNo.Contains(search)) ||
                    (mo.OtherRegNo != null && mo.OtherRegNo.Contains(search)) ||
                    (mo.Member != null && mo.Member.Name != null && mo.Member.Name.Contains(search)) ||
                    (mo.Organisation != null && mo.Organisation.Name != null && mo.Organisation.Name.Contains(search)));
            }

            var totalCount = await query.CountAsync();
            var memberOrganisations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(mo => MapToMemberOrganisationDto(mo))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(memberOrganisations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving member organisations");
            return StatusCode(500, new { message = "An error occurred while retrieving member organisations" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberOrganisationDto>> GetMemberOrganisation(int id)
    {
        try
        {
            var memberOrganisation = await _context.MemberOrganisations
                .Include(mo => mo.Member)
                .Include(mo => mo.Organisation)
                .FirstOrDefaultAsync(mo => mo.Id == id);

            if (memberOrganisation == null)
            {
                return NotFound(new { message = "Member organisation not found" });
            }

            return Ok(MapToMemberOrganisationDto(memberOrganisation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving member organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the member organisation" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<MemberOrganisationDto>> CreateMemberOrganisation([FromBody] MemberOrganisationDto memberOrganisationDto)
    {
        try
        {
            // Check if member-organisation relationship already exists
            var existingRelation = await _context.MemberOrganisations
                .FirstOrDefaultAsync(mo => mo.MemberId == memberOrganisationDto.MemberId &&
                                         mo.OrganisationId == memberOrganisationDto.OrganisationId);

            if (existingRelation != null)
            {
                return BadRequest(new { message = "Member is already associated with this organisation" });
            }

            var memberOrganisation = new MemberOrganisation
            {
                MemberId = memberOrganisationDto.MemberId,
                OrganisationId = memberOrganisationDto.OrganisationId,
                RegNo = memberOrganisationDto.RegNo,
                OtherRegNo = memberOrganisationDto.OtherRegNo,
                YearOfRegistration = memberOrganisationDto.YearOfRegistration,
                JoinedOn = memberOrganisationDto.JoinedOn,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? "System"
            };

            _context.MemberOrganisations.Add(memberOrganisation);
            await _context.SaveChangesAsync();

            // Reload with includes
            memberOrganisation = await _context.MemberOrganisations
                .Include(mo => mo.Member)
                .Include(mo => mo.Organisation)
                .FirstAsync(mo => mo.Id == memberOrganisation.Id);

            return CreatedAtAction(nameof(GetMemberOrganisation),
                new { id = memberOrganisation.Id },
                MapToMemberOrganisationDto(memberOrganisation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating member organisation");
            return StatusCode(500, new { message = "An error occurred while creating the member organisation" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMemberOrganisation(int id, [FromBody] MemberOrganisationDto memberOrganisationDto)
    {
        try
        {
            var memberOrganisation = await _context.MemberOrganisations.FindAsync(id);
            if (memberOrganisation == null)
            {
                return NotFound(new { message = "Member organisation not found" });
            }

            // Check for conflicting relationships (excluding current record)
            var conflictingRelation = await _context.MemberOrganisations
                .FirstOrDefaultAsync(mo => mo.Id != id &&
                                         mo.MemberId == memberOrganisationDto.MemberId &&
                                         mo.OrganisationId == memberOrganisationDto.OrganisationId);

            if (conflictingRelation != null)
            {
                return BadRequest(new { message = "Member is already associated with this organisation" });
            }

            memberOrganisation.MemberId = memberOrganisationDto.MemberId;
            memberOrganisation.OrganisationId = memberOrganisationDto.OrganisationId;
            memberOrganisation.RegNo = memberOrganisationDto.RegNo;
            memberOrganisation.OtherRegNo = memberOrganisationDto.OtherRegNo;
            memberOrganisation.YearOfRegistration = memberOrganisationDto.YearOfRegistration;
            memberOrganisation.JoinedOn = memberOrganisationDto.JoinedOn;
            memberOrganisation.IsActive = memberOrganisationDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the member organisation" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMemberOrganisation(int id)
    {
        try
        {
            var memberOrganisation = await _context.MemberOrganisations.FindAsync(id);
            if (memberOrganisation == null)
            {
                return NotFound(new { message = "Member organisation not found" });
            }

            memberOrganisation.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting member organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the member organisation" });
        }
    }

    private static MemberOrganisationDto MapToMemberOrganisationDto(MemberOrganisation memberOrganisation)
    {
        return new MemberOrganisationDto
        {
            Id = memberOrganisation.Id,
            MemberId = memberOrganisation.MemberId,
            OrganisationId = memberOrganisation.OrganisationId,
            RegNo = memberOrganisation.RegNo,
            OtherRegNo = memberOrganisation.OtherRegNo,
            YearOfRegistration = memberOrganisation.YearOfRegistration,
            JoinedOn = memberOrganisation.JoinedOn,
            IsActive = memberOrganisation.IsActive,
            Member = memberOrganisation.Member != null ? new MemberDto
            {
                Id = memberOrganisation.Member.Id,
                Name = memberOrganisation.Member.Name,
                Email = memberOrganisation.Member.Email,
                Phone = memberOrganisation.Member.Phone
            } : null,
            Organisation = memberOrganisation.Organisation != null ? new OrganisationDto
            {
                Id = memberOrganisation.Organisation.Id,
                Name = memberOrganisation.Organisation.Name,
                RegistrationNumber = memberOrganisation.Organisation.RegistrationNumber
            } : null
        };
    }
}