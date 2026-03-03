using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EventsController> _logger;

    public EventsController(ApplicationDbContext context, ILogger<EventsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetEvents(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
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

            var query = _context.Events.Where(e => e.IsActive); // Apply IsActive filter first

            if (fromDate.HasValue)
            {
                query = query.Where(e => e.FromDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(e => e.ToDate <= toDate.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(e =>
                    (e.Title != null && e.Title.Contains(search)) ||
                    (e.Description != null && e.Description.Contains(search)));
            }

            var totalCount = await query.CountAsync(); // Count after all filters including IsActive
            var events = await query
                .OrderBy(e => e.FromDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => MapToEventDto(e))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            return Ok(events);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving events");
            return StatusCode(500, new { message = "An error occurred while retrieving events" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EventDto>> GetEvent(int id)
    {
        try
        {
            var eventItem = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound(new { message = "Event not found" });
            }

            return Ok(MapToEventDto(eventItem));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving event {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the event" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<EventDto>> CreateEvent([FromBody] EventDto eventDto)
    {
        try
        {
            var eventItem = new Event
            {
                Title = eventDto.Title,
                Description = eventDto.Description,
                FileUrl1 = eventDto.FileUrl1,
                FileUrl2 = eventDto.FileUrl2,
                Image = eventDto.Image,
                FromDate = eventDto.FromDate,
                ToDate = eventDto.ToDate,
                CreatedBy = User.Identity?.Name ?? "System",
                IsActive = true
            };

            _context.Events.Add(eventItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEvent), new { id = eventItem.Id }, MapToEventDto(eventItem));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating event");
            return StatusCode(500, new { message = "An error occurred while creating the event" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDto eventDto)
    {
        try
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound(new { message = "Event not found" });
            }

            eventItem.Title = eventDto.Title;
            eventItem.Description = eventDto.Description;
            eventItem.FileUrl1 = eventDto.FileUrl1;
            eventItem.FileUrl2 = eventDto.FileUrl2;
            eventItem.FromDate = eventDto.FromDate;
            eventItem.ToDate = eventDto.ToDate;
            eventItem.IsActive = eventDto.IsActive;

            if (eventDto.Image != null)
                eventItem.Image = eventDto.Image;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating event {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the event" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        try
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound(new { message = "Event not found" });
            }

            eventItem.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting event {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the event" });
        }
    }

    private static EventDto MapToEventDto(Event eventItem)
    {
        return new EventDto
        {
            Id = eventItem.Id,
            Title = eventItem.Title,
            Description = eventItem.Description,
            FileUrl1 = eventItem.FileUrl1,
            FileUrl2 = eventItem.FileUrl2,
            Image = eventItem.Image,
            FromDate = eventItem.FromDate,
            ToDate = eventItem.ToDate,
            IsActive = eventItem.IsActive,
            CreatedOn = eventItem.CreatedOn
        };
    }
}