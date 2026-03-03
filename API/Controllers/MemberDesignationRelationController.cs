using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MemberDesignationRelationController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MemberDesignationRelationController> _logger;

    public MemberDesignationRelationController(ApplicationDbContext context, ILogger<MemberDesignationRelationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDesignationRelationDto>>> GetMemberDesignationRelations(
        [FromQuery] int? memberId = null,
        [FromQuery] int? designationId = null,
        [FromQuery] int? sessionId = null,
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

            var query = _context.MemberDesignationRelations
                .Include(mdr => mdr.Member)
                .Include(mdr => mdr.Designation)
                .Include(mdr => mdr.Session)
                .Where(mdr => mdr.IsActive);

            if (memberId.HasValue)
            {
                query = query.Where(mdr => mdr.MemberId == memberId.Value);
            }

            if (designationId.HasValue)
            {
                query = query.Where(mdr => mdr.DesignationId == designationId.Value);
            }

            if (sessionId.HasValue)
            {
                query = query.Where(mdr => mdr.SessionId == sessionId.Value);
            }

            if (organisationId.HasValue)
            {
                query = query.Where(mdr => mdr.OrganisationId == organisationId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(mdr =>
                    (mdr.Member != null && mdr.Member.Name != null && mdr.Member.Name.Contains(search)) ||
                    (mdr.Designation != null && mdr.Designation.Name != null && mdr.Designation.Name.Contains(search)) ||
                    (mdr.Session != null && mdr.Session.SessionYears != null && mdr.Session.SessionYears.Contains(search)));
            }

            var totalCount = await query.CountAsync();
            var memberDesignationRelations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(mdr => MapToMemberDesignationRelationDto(mdr))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(memberDesignationRelations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving member designation relations");
            return StatusCode(500, new { message = "An error occurred while retrieving member designation relations" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberDesignationRelationDto>> GetMemberDesignationRelation(int id)
    {
        try
        {
            var memberDesignationRelation = await _context.MemberDesignationRelations
                .Include(mdr => mdr.Member)
                .Include(mdr => mdr.Designation)
                .Include(mdr => mdr.Session)
                .FirstOrDefaultAsync(mdr => mdr.Id == id);

            if (memberDesignationRelation == null)
            {
                return NotFound(new { message = "Member designation relation not found" });
            }

            return Ok(MapToMemberDesignationRelationDto(memberDesignationRelation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving member designation relation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the member designation relation" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<MemberDesignationRelationDto>> CreateMemberDesignationRelation([FromBody] MemberDesignationRelationDto memberDesignationRelationDto)
    {
        try
        {
            var memberDesignationRelation = new MemberDesignationRelation
            {
                OrganisationId = memberDesignationRelationDto.OrganisationId,
                MemberId = memberDesignationRelationDto.MemberId,
                DesignationId = memberDesignationRelationDto.DesignationId,
                SessionId = memberDesignationRelationDto.SessionId,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? "System"
            };

            _context.MemberDesignationRelations.Add(memberDesignationRelation);
            await _context.SaveChangesAsync();

            // Reload with includes
            memberDesignationRelation = await _context.MemberDesignationRelations
                .Include(mdr => mdr.Member)
                .Include(mdr => mdr.Designation)
                .Include(mdr => mdr.Session)
                .FirstAsync(mdr => mdr.Id == memberDesignationRelation.Id);

            return CreatedAtAction(nameof(GetMemberDesignationRelation),
                new { id = memberDesignationRelation.Id },
                MapToMemberDesignationRelationDto(memberDesignationRelation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating member designation relation");
            return StatusCode(500, new { message = "An error occurred while creating the member designation relation" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMemberDesignationRelation(int id, [FromBody] MemberDesignationRelationDto memberDesignationRelationDto)
    {
        try
        {
            var memberDesignationRelation = await _context.MemberDesignationRelations.FindAsync(id);
            if (memberDesignationRelation == null)
            {
                return NotFound(new { message = "Member designation relation not found" });
            }

            memberDesignationRelation.OrganisationId = memberDesignationRelationDto.OrganisationId;
            memberDesignationRelation.MemberId = memberDesignationRelationDto.MemberId;
            memberDesignationRelation.DesignationId = memberDesignationRelationDto.DesignationId;
            memberDesignationRelation.SessionId = memberDesignationRelationDto.SessionId;
            memberDesignationRelation.IsActive = memberDesignationRelationDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member designation relation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the member designation relation" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMemberDesignationRelation(int id)
    {
        try
        {
            var memberDesignationRelation = await _context.MemberDesignationRelations.FindAsync(id);
            if (memberDesignationRelation == null)
            {
                return NotFound(new { message = "Member designation relation not found" });
            }

            memberDesignationRelation.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting member designation relation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the member designation relation" });
        }
    }

    private static MemberDesignationRelationDto MapToMemberDesignationRelationDto(MemberDesignationRelation memberDesignationRelation)
    {
        return new MemberDesignationRelationDto
        {
            Id = memberDesignationRelation.Id,
            OrganisationId = memberDesignationRelation.OrganisationId,
            MemberId = memberDesignationRelation.MemberId,
            DesignationId = memberDesignationRelation.DesignationId,
            SessionId = memberDesignationRelation.SessionId,
            IsActive = memberDesignationRelation.IsActive,
            CreatedOn = memberDesignationRelation.CreatedOn,
            Member = memberDesignationRelation.Member != null ? new MemberDto
            {
                Id = memberDesignationRelation.Member.Id,
                Name = memberDesignationRelation.Member.Name,
                Email = memberDesignationRelation.Member.Email,
                Phone = memberDesignationRelation.Member.Phone
            } : null,
            Designation = memberDesignationRelation.Designation != null ? new DesignationDto
            {
                Id = memberDesignationRelation.Designation.Id,
                Name = memberDesignationRelation.Designation.Name
            } : null,
            Session = memberDesignationRelation.Session != null ? new SessionDto
            {
                Id = memberDesignationRelation.Session.Id,
                SessionYears = memberDesignationRelation.Session.SessionYears,
                ShortSession = memberDesignationRelation.Session.ShortSession
            } : null,
            Organisation = new OrganisationDto
            {
                Id = memberDesignationRelation.OrganisationId
            }
        };
    }
}