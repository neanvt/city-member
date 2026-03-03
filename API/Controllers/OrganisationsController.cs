using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganisationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrganisationsController> _logger;

    public OrganisationsController(ApplicationDbContext context, ILogger<OrganisationsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrganisationDto>>> GetOrganisations(
        [FromQuery] string? city = null,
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

            var query = _context.Organisations.Where(o => o.IsActive); // Apply IsActive filter first

            // Filter by city if specified
            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(o => o.City != null && o.City.ToLower() == city.ToLower());
            }

            // Search filter
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(o =>
                    (o.Name != null && o.Name.Contains(search)) ||
                    (o.Email != null && o.Email.Contains(search)) ||
                    (o.Phone != null && o.Phone.Contains(search)) ||
                    (o.RegistrationNumber != null && o.RegistrationNumber.Contains(search)));
            }

            // Apply pagination
            var totalCount = await query.CountAsync(); // Count after all filters including IsActive
            var organisations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => MapToOrganisationDto(o))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = totalCount.ToString();
            Response.Headers["X-Page"] = page.ToString();
            Response.Headers["X-Page-Size"] = pageSize.ToString();

            return Ok(organisations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organisations");
            return StatusCode(500, new { message = "An error occurred while retrieving organisations" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrganisationDto>> GetOrganisation(int id)
    {
        try
        {
            var organisation = await _context.Organisations
                .Include(o => o.MemberOrganisations.Where(mo => mo.IsActive))
                    .ThenInclude(mo => mo.Member)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (organisation == null)
            {
                return NotFound(new { message = "Organisation not found" });
            }

            return Ok(MapToOrganisationDto(organisation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the organisation" });
        }
    }

    [HttpGet("{id}/members")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetOrganisationMembers(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var organisation = await _context.Organisations.FindAsync(id);
            if (organisation == null)
            {
                return NotFound(new { message = "Organisation not found" });
            }

            var query = _context.MemberOrganisations
                .Where(mo => mo.OrganisationId == id && mo.IsActive)
                .Include(mo => mo.Member)
                .Select(mo => mo.Member!);

            // Validate pagination parameters
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100; // Limit maximum page size

            var totalCount = await query.CountAsync();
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
            _logger.LogError(ex, "Error retrieving members for organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving organisation members" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<OrganisationDto>> CreateOrganisation([FromBody] OrganisationDto organisationDto)
    {
        try
        {
            var organisation = new Organisation
            {
                RegistrationNumber = organisationDto.RegistrationNumber,
                Name = organisationDto.Name,
                Address = organisationDto.Address,
                City = organisationDto.City,
                State = organisationDto.State,
                Country = organisationDto.Country,
                Pincode = organisationDto.Pincode,
                Phone = organisationDto.Phone,
                Email = organisationDto.Email,
                WebsiteUrl = organisationDto.WebsiteUrl,
                Logo = organisationDto.Logo,
                FBUrl = organisationDto.FBUrl,
                InstaUrl = organisationDto.InstaUrl,
                YouTubeUrl = organisationDto.YouTubeUrl,
                CreatedBy = User.Identity?.Name ?? "System",
                IsActive = true
            };

            _context.Organisations.Add(organisation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrganisation), new { id = organisation.Id }, MapToOrganisationDto(organisation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating organisation");
            return StatusCode(500, new { message = "An error occurred while creating the organisation" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrganisation(int id, [FromBody] OrganisationDto organisationDto)
    {
        try
        {
            var organisation = await _context.Organisations.FindAsync(id);
            if (organisation == null)
            {
                return NotFound(new { message = "Organisation not found" });
            }

            // Update organisation properties
            organisation.RegistrationNumber = organisationDto.RegistrationNumber;
            organisation.Name = organisationDto.Name;
            organisation.Address = organisationDto.Address;
            organisation.City = organisationDto.City;
            organisation.State = organisationDto.State;
            organisation.Country = organisationDto.Country;
            organisation.Pincode = organisationDto.Pincode;
            organisation.Phone = organisationDto.Phone;
            organisation.Email = organisationDto.Email;
            organisation.WebsiteUrl = organisationDto.WebsiteUrl;
            organisation.FBUrl = organisationDto.FBUrl;
            organisation.InstaUrl = organisationDto.InstaUrl;
            organisation.YouTubeUrl = organisationDto.YouTubeUrl;
            organisation.IsActive = organisationDto.IsActive;

            // Update logo only if provided
            if (organisationDto.Logo != null)
                organisation.Logo = organisationDto.Logo;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the organisation" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrganisation(int id)
    {
        try
        {
            var organisation = await _context.Organisations.FindAsync(id);
            if (organisation == null)
            {
                return NotFound(new { message = "Organisation not found" });
            }

            // Soft delete
            organisation.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting organisation {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the organisation" });
        }
    }

    private static OrganisationDto MapToOrganisationDto(Organisation organisation)
    {
        return new OrganisationDto
        {
            Id = organisation.Id,
            RegistrationNumber = organisation.RegistrationNumber,
            Name = organisation.Name,
            Address = organisation.Address,
            City = organisation.City,
            State = organisation.State,
            Country = organisation.Country,
            Pincode = organisation.Pincode,
            Phone = organisation.Phone,
            Email = organisation.Email,
            WebsiteUrl = organisation.WebsiteUrl,
            Logo = organisation.Logo,
            FBUrl = organisation.FBUrl,
            InstaUrl = organisation.InstaUrl,
            YouTubeUrl = organisation.YouTubeUrl,
            IsActive = organisation.IsActive,
            CreatedOn = organisation.CreatedOn
        };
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
            Email = member.Email,
            Phone = member.Phone,
            WhatsApp = member.WhatsApp,
            Address = member.Address,
            City = member.City,
            State = member.State,
            Country = member.Country,
            Pincode = member.Pincode,
            Occupation = member.Occupation,
            BusinessName = member.BusinessName,
            IsActive = member.IsActive,
            CreatedOn = member.CreatedOn
        };
    }
}