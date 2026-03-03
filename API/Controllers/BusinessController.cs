using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BusinessController> _logger;

    public BusinessController(ApplicationDbContext context, ILogger<BusinessController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BusinessDto>>> GetBusinesses(
        [FromQuery] int? memberId = null,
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

            var query = _context.Businesses.Include(b => b.Member).Where(b => b.IsActive); // Apply IsActive filter first

            if (memberId.HasValue)
            {
                query = query.Where(b => b.MemberId == memberId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b =>
                    (b.Name != null && b.Name.Contains(search)) ||
                    (b.AboutBusiness != null && b.AboutBusiness.Contains(search)) ||
                    (b.Email != null && b.Email.Contains(search)));
            }

            var totalCount = await query.CountAsync(); // Count after all filters including IsActive
            var businesses = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => MapToBusinessDto(b))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            return Ok(businesses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving businesses");
            return StatusCode(500, new { message = "An error occurred while retrieving businesses" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BusinessDto>> GetBusiness(int id)
    {
        try
        {
            var business = await _context.Businesses
                .Include(b => b.Member)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (business == null)
            {
                return NotFound(new { message = "Business not found" });
            }

            return Ok(MapToBusinessDto(business));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving business {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the business" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<BusinessDto>> CreateBusiness([FromBody] BusinessDto businessDto)
    {
        try
        {
            var business = new Business
            {
                Name = businessDto.Name,
                MemberId = businessDto.MemberId,
                AboutBusiness = businessDto.AboutBusiness,
                Address = businessDto.Address,
                City = businessDto.City,
                Pincode = businessDto.Pincode,
                State = businessDto.State,
                Country = businessDto.Country,
                Phone = businessDto.Phone,
                Email = businessDto.Email,
                WebsiteUrl = businessDto.WebsiteUrl,
                FBUrl = businessDto.FBUrl,
                InstaUrl = businessDto.InstaUrl,
                LinkedInUrl = businessDto.LinkedInUrl,
                XUrl = businessDto.XUrl,
                YouTubeUrl = businessDto.YouTubeUrl,
                Logo = businessDto.Logo,
                Photo1 = businessDto.Photo1,
                Photo2 = businessDto.Photo2,
                Photo3 = businessDto.Photo3,
                Photo4 = businessDto.Photo4,
                Photo5 = businessDto.Photo5,
                CreatedBy = User.Identity?.Name ?? "System",
                IsActive = true
            };

            _context.Businesses.Add(business);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBusiness), new { id = business.Id }, MapToBusinessDto(business));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating business");
            return StatusCode(500, new { message = "An error occurred while creating the business" });
        }
    }

    private static BusinessDto MapToBusinessDto(Business business)
    {
        return new BusinessDto
        {
            Id = business.Id,
            Name = business.Name,
            MemberId = business.MemberId,
            AboutBusiness = business.AboutBusiness,
            Address = business.Address,
            City = business.City,
            Pincode = business.Pincode,
            State = business.State,
            Country = business.Country,
            Phone = business.Phone,
            Email = business.Email,
            WebsiteUrl = business.WebsiteUrl,
            FBUrl = business.FBUrl,
            InstaUrl = business.InstaUrl,
            LinkedInUrl = business.LinkedInUrl,
            XUrl = business.XUrl,
            YouTubeUrl = business.YouTubeUrl,
            Logo = business.Logo,
            Photo1 = business.Photo1,
            Photo2 = business.Photo2,
            Photo3 = business.Photo3,
            Photo4 = business.Photo4,
            Photo5 = business.Photo5,
            IsActive = business.IsActive,
            CreatedOn = business.CreatedOn
        };
    }
}