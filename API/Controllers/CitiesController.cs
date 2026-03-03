using API.Data;
using API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CitiesController> _logger;

    public CitiesController(ApplicationDbContext context, ILogger<CitiesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetCities()
    {
        try
        {
            var cities = await _context.Cities
                .Where(c => c.IsActive)
                .OrderBy(c => c.Sequence)
                .ThenBy(c => c.Name)
                .Select(c => new CityDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    State = c.State,
                    Country = c.Country,
                    Sequence = c.Sequence,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedOn = c.CreatedOn
                })
                .ToListAsync();

            return Ok(cities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cities");
            return StatusCode(500, new { message = "An error occurred while retrieving cities" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCity(int id)
    {
        try
        {
            var city = await _context.Cities
                .Where(c => c.Id == id && c.IsActive)
                .Select(c => new CityDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    State = c.State,
                    Country = c.Country,
                    Sequence = c.Sequence,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedOn = c.CreatedOn
                })
                .FirstOrDefaultAsync();

            if (city == null)
            {
                return NotFound(new { message = "City not found" });
            }

            return Ok(city);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving city with ID {CityId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the city" });
        }
    }
}