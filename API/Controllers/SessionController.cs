using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SessionController> _logger;

    public SessionController(ApplicationDbContext context, ILogger<SessionController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessions(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100;

            var query = _context.Sessions.Where(s => s.IsActive);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s =>
                    (s.SessionYears != null && s.SessionYears.Contains(search)) ||
                    (s.ShortSession != null && s.ShortSession.Contains(search)));
            }

            var totalCount = await query.CountAsync();
            var sessions = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SessionDto
                {
                    Id = s.Id,
                    SessionYears = s.SessionYears,
                    ShortSession = s.ShortSession,
                    FromDate = s.FromDate,
                    ToDate = s.ToDate,
                    IsActive = s.IsActive,
                    CreatedOn = s.CreatedOn
                })
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(sessions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving sessions");
            return StatusCode(500, new { message = "An error occurred while retrieving sessions" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SessionDto>> GetSession(int id)
    {
        try
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
            {
                return NotFound(new { message = "Session not found" });
            }

            return Ok(new SessionDto
            {
                Id = session.Id,
                SessionYears = session.SessionYears,
                ShortSession = session.ShortSession,
                FromDate = session.FromDate,
                ToDate = session.ToDate,
                IsActive = session.IsActive,
                CreatedOn = session.CreatedOn
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving session {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the session" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<SessionDto>> CreateSession([FromBody] SessionDto sessionDto)
    {
        try
        {
            var existingSession = await _context.Sessions
                .FirstOrDefaultAsync(s => s.SessionYears == sessionDto.SessionYears);

            if (existingSession != null)
            {
                return BadRequest(new { message = "Session with these years already exists" });
            }

            var session = new Session
            {
                SessionYears = sessionDto.SessionYears,
                ShortSession = sessionDto.ShortSession,
                FromDate = sessionDto.FromDate,
                ToDate = sessionDto.ToDate,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? "System"
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSession), new { id = session.Id }, new SessionDto
            {
                Id = session.Id,
                SessionYears = session.SessionYears,
                ShortSession = session.ShortSession,
                FromDate = session.FromDate,
                ToDate = session.ToDate,
                IsActive = session.IsActive,
                CreatedOn = session.CreatedOn
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session");
            return StatusCode(500, new { message = "An error occurred while creating the session" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSession(int id, [FromBody] SessionDto sessionDto)
    {
        try
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
            {
                return NotFound(new { message = "Session not found" });
            }

            var conflictingSession = await _context.Sessions
                .FirstOrDefaultAsync(s => s.Id != id && s.SessionYears == sessionDto.SessionYears);

            if (conflictingSession != null)
            {
                return BadRequest(new { message = "Another session with these years already exists" });
            }

            session.SessionYears = sessionDto.SessionYears;
            session.ShortSession = sessionDto.ShortSession;
            session.FromDate = sessionDto.FromDate;
            session.ToDate = sessionDto.ToDate;
            session.IsActive = sessionDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the session" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        try
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
            {
                return NotFound(new { message = "Session not found" });
            }

            session.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting session {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the session" });
        }
    }
}