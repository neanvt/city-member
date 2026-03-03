using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public interface ISeedDataService
{
    Task SeedDataAsync();
}

public class SeedDataService : ISeedDataService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly ILogger<SeedDataService> _logger;

    public SeedDataService(
        ApplicationDbContext context,
        IPasswordService passwordService,
        ILogger<SeedDataService> logger)
    {
        _context = context;
        _passwordService = passwordService;
        _logger = logger;
    }

    public async Task SeedDataAsync()
    {
        try
        {
            // Check if data already exists
            if (await _context.Cities.AnyAsync() || await _context.Organisations.AnyAsync())
            {
                _logger.LogInformation("Seed data already exists. Checking if users need to be seeded...");
                await SeedUsersForExistingMembersAsync();
                return;
            }

            _logger.LogInformation("Starting data seeding...");

            await SeedUserTypesAsync();
            await SeedCitiesAsync();
            await SeedDesignationsAsync();
            await SeedSessionsAsync();
            await SeedOrganisationsAsync();
            await SeedMembersAsync();
            await SeedBusinessesAsync();
            await SeedEventsAsync();

            await _context.SaveChangesAsync();
            _logger.LogInformation("Data seeding completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during data seeding");
            throw;
        }
    }

    private async Task SeedUserTypesAsync()
    {
        var userTypes = new[]
        {
            new UserType { Name = "Admin", Description = "System Administrator" },
            new UserType { Name = "Member", Description = "Organization Member" },
            new UserType { Name = "Officer", Description = "Organization Officer" },
            new UserType { Name = "President", Description = "Organization President" }
        };

        _context.UserTypes.AddRange(userTypes);
        await _context.SaveChangesAsync();
    }

    private async Task SeedCitiesAsync()
    {
        var cities = new[]
        {
            new City
            {
                Name = "Mathura",
                State = "Uttar Pradesh",
                Country = "India",
                Sequence = 1,
                Description = "Birthplace of Lord Krishna, known for its spiritual significance and rich cultural heritage."
            },
            new City
            {
                Name = "Agra",
                State = "Uttar Pradesh",
                Country = "India",
                Sequence = 2,
                Description = "Home to the magnificent Taj Mahal and other Mughal architectural marvels."
            }
        };

        _context.Cities.AddRange(cities);
        await _context.SaveChangesAsync();
    }

    private async Task SeedDesignationsAsync()
    {
        var designations = new[]
        {
            new Designation { Name = "President", Sequence = 1, Description = "Organization President" },
            new Designation { Name = "Vice President", Sequence = 2, Description = "Organization Vice President" },
            new Designation { Name = "Secretary", Sequence = 3, Description = "Organization Secretary" },
            new Designation { Name = "Treasurer", Sequence = 4, Description = "Organization Treasurer" },
            new Designation { Name = "Joint Secretary", Sequence = 5, Description = "Organization Joint Secretary" },
            new Designation { Name = "Executive Member", Sequence = 6, Description = "Executive Committee Member" },
            new Designation { Name = "General Member", Sequence = 7, Description = "General Organization Member" }
        };

        _context.Designations.AddRange(designations);
        await _context.SaveChangesAsync();
    }

    private async Task SeedSessionsAsync()
    {
        var sessions = new[]
        {
            new Session
            {
                SessionYears = "2023-2024",
                ShortSession = "2023-24",
                FromDate = new DateOnly(2023, 4, 1),
                ToDate = new DateOnly(2024, 3, 31)
            },
            new Session
            {
                SessionYears = "2024-2025",
                ShortSession = "2024-25",
                FromDate = new DateOnly(2024, 4, 1),
                ToDate = new DateOnly(2025, 3, 31)
            }
        };

        _context.Sessions.AddRange(sessions);
        await _context.SaveChangesAsync();
    }

    private async Task SeedOrganisationsAsync()
    {
        var cities = await _context.Cities.ToListAsync();
        var organisations = new List<Organisation>();

        foreach (var city in cities)
        {
            var cityOrgs = new[]
            {
                new Organisation
                {
                    RegistrationNumber = $"{city.Name.ToUpper()}/BT/001",
                    Name = $"{city.Name} Business Trust",
                    Address = $"Main Market, {city.Name}",
                    City = city.Name,
                    State = city.State,
                    Country = city.Country,
                    Pincode = city.Name == "Mathura" ? "281001" : "282001",
                    Phone = city.Name == "Mathura" ? "+91-565-2501234" : "+91-562-2501234",
                    Email = $"info@{city.Name.ToLower()}businesstrust.org",
                    WebsiteUrl = $"https://www.{city.Name.ToLower()}businesstrust.org",
                    FBUrl = $"https://facebook.com/{city.Name.ToLower()}businesstrust",
                    InstaUrl = $"https://instagram.com/{city.Name.ToLower()}businesstrust"
                },
                new Organisation
                {
                    RegistrationNumber = $"{city.Name.ToUpper()}/TF/001",
                    Name = $"{city.Name} Traders Federation",
                    Address = $"Trade Center, {city.Name}",
                    City = city.Name,
                    State = city.State,
                    Country = city.Country,
                    Pincode = city.Name == "Mathura" ? "281002" : "282002",
                    Phone = city.Name == "Mathura" ? "+91-565-2502345" : "+91-562-2502345",
                    Email = $"contact@{city.Name.ToLower()}traders.org",
                    WebsiteUrl = $"https://www.{city.Name.ToLower()}traders.org"
                },
                new Organisation
                {
                    RegistrationNumber = $"{city.Name.ToUpper()}/CC/001",
                    Name = $"{city.Name} Chamber of Commerce",
                    Address = $"Chamber House, {city.Name}",
                    City = city.Name,
                    State = city.State,
                    Country = city.Country,
                    Pincode = city.Name == "Mathura" ? "281003" : "282003",
                    Phone = city.Name == "Mathura" ? "+91-565-2503456" : "+91-562-2503456",
                    Email = $"secretary@{city.Name.ToLower()}chamber.org",
                    WebsiteUrl = $"https://www.{city.Name.ToLower()}chamber.org"
                }
            };

            organisations.AddRange(cityOrgs);
        }

        _context.Organisations.AddRange(organisations);
        await _context.SaveChangesAsync();
    }

    private async Task SeedMembersAsync()
    {
        var organisations = await _context.Organisations.ToListAsync();
        var userType = await _context.UserTypes.FirstAsync(ut => ut.Name == "Member");

        var members = new List<Member>();
        var users = new List<User>();
        var memberOrganisations = new List<MemberOrganisation>();

        var memberData = GetSampleMemberData();
        var commonMembers = new List<Member>(); // Store common members

        foreach (var org in organisations)
        {
            var orgMembers = new List<Member>();

            // Add 15-17 unique members per organization
            for (int i = 0; i < 17; i++)
            {
                var memberInfo = memberData[new Random().Next(memberData.Length)];
                var uniqueId = $"{org.Id}{i:D3}";

                var member = new Member
                {
                    FirstName = memberInfo.FirstName,
                    MiddleName = memberInfo.MiddleName,
                    LastName = memberInfo.LastName,
                    Name = $"{memberInfo.FirstName} {memberInfo.MiddleName} {memberInfo.LastName}".Replace("  ", " ").Trim(),
                    Gender = memberInfo.Gender,
                    SpouseName = memberInfo.SpouseName,
                    Email = $"{memberInfo.FirstName.ToLower()}.{memberInfo.LastName.ToLower()}{uniqueId}@email.com",
                    Phone = $"+91{9000000000 + long.Parse(uniqueId)}",
                    WhatsApp = $"+91{9000000000 + long.Parse(uniqueId)}",
                    DateOfBirth = memberInfo.DateOfBirth,
                    DateOfMarriage = memberInfo.DateOfMarriage,
                    SpouseDOB = memberInfo.SpouseDOB,
                    Address = $"{new Random().Next(1, 999)} {GetRandomStreet()}, {org.City}",
                    City = org.City,
                    State = org.State,
                    Country = org.Country,
                    Pincode = org.Pincode,
                    Occupation = memberInfo.Occupation,
                    BusinessName = memberInfo.BusinessName,
                    Type = "Active",
                    Hobby = memberInfo.Hobby,
                    Skill = memberInfo.Skill,
                    MemberPhoto = GenerateRandomImage(), // Simulate AI-generated image
                    SpousePhoto = memberInfo.SpouseName != null ? GenerateRandomImage() : null,
                    CreatedBy = "System"
                };

                members.Add(member);
                orgMembers.Add(member);

                // Create MemberOrganisation relation
                var memberOrg = new MemberOrganisation
                {
                    Member = member,
                    Organisation = org,
                    RegNo = $"REG{uniqueId}",
                    YearOfRegistration = "2024",
                    CreatedBy = "System"
                };
                memberOrganisations.Add(memberOrg);
            }

            // Store first 3 members from first 2 organizations as common members
            if (organisations.IndexOf(org) < 2)
            {
                commonMembers.AddRange(orgMembers.Take(3));
            }
        }

        // Add common members to other organizations
        foreach (var commonMember in commonMembers)
        {
            foreach (var org in organisations.Skip(2)) // Skip first 2 orgs where they already exist
            {
                var memberOrg = new MemberOrganisation
                {
                    Member = commonMember,
                    Organisation = org,
                    RegNo = $"COMMON{org.Id}{commonMember.FirstName}",
                    YearOfRegistration = "2024",
                    CreatedBy = "System"
                };
                memberOrganisations.Add(memberOrg);
            }
        }

        _context.Members.AddRange(members);
        await _context.SaveChangesAsync();

        _context.MemberOrganisations.AddRange(memberOrganisations);
        await _context.SaveChangesAsync();

        // Create users for all members with password "123"
        foreach (var member in members)
        {
            var hashedPassword = _passwordService.HashPassword("123", out var salt);

            var user = new User
            {
                Name = member.Name,
                Username = member.Email.Split('@')[0], // Use email prefix as username
                Phone = member.Phone,
                Email = member.Email,
                MemberId = member.Id,
                UserTypeId = userType.Id,
                PasswordHash = hashedPassword,
                PasswordSalt = salt,
                MustChangePassword = false,
                IsUsingAutoPassword = true,
                CreatedBy = "System"
            };

            users.Add(user);
        }

        _context.Users.AddRange(users);
        await _context.SaveChangesAsync();
    }

    private async Task SeedBusinessesAsync()
    {
        var members = await _context.Members.ToListAsync();
        var businesses = new List<Business>();

        foreach (var member in members)
        {
            var businessInfo = GetRandomBusinessInfo();

            var business = new Business
            {
                Name = businessInfo.Name,
                MemberId = member.Id,
                AboutBusiness = businessInfo.Description,
                Address = member.Address,
                City = member.City,
                State = member.State,
                Country = member.Country,
                Pincode = member.Pincode,
                Phone = member.Phone,
                Email = $"business@{member.Email.Split('@')[0]}.com",
                WebsiteUrl = $"https://www.{member.Email.Split('@')[0]}business.com",
                FBUrl = $"https://facebook.com/{member.Email.Split('@')[0]}business",
                InstaUrl = $"https://instagram.com/{member.Email.Split('@')[0]}business",
                Logo = GenerateRandomImage(),
                Photo1 = GenerateRandomImage(),
                Photo2 = GenerateRandomImage(),
                Photo3 = GenerateRandomImage(),
                CreatedBy = "System"
            };

            businesses.Add(business);
        }

        _context.Businesses.AddRange(businesses);
        await _context.SaveChangesAsync();
    }

    private async Task SeedEventsAsync()
    {
        var organisations = await _context.Organisations.ToListAsync();
        var events = new List<Event>();

        foreach (var org in organisations)
        {
            var orgEvents = new[]
            {
                new Event
                {
                    Title = $"{org.Name} Annual Meeting 2024",
                    Description = $"Annual general meeting of {org.Name} to discuss yearly activities, financial reports, and future plans. All members are requested to attend.",
                    FromDate = DateTime.Now.AddDays(30),
                    ToDate = DateTime.Now.AddDays(30).AddHours(4),
                    Image = GenerateRandomImage(),
                    CreatedBy = "System"
                },
                new Event
                {
                    Title = $"Business Networking Session - {org.City}",
                    Description = $"A networking event for business owners and entrepreneurs in {org.City}. Connect with like-minded individuals and explore collaboration opportunities.",
                    FromDate = DateTime.Now.AddDays(15),
                    ToDate = DateTime.Now.AddDays(15).AddHours(3),
                    Image = GenerateRandomImage(),
                    CreatedBy = "System"
                },
                new Event
                {
                    Title = $"{org.Name} Festival Celebration",
                    Description = $"Join us for the annual festival celebration organized by {org.Name}. Cultural programs, food stalls, and community activities.",
                    FromDate = DateTime.Now.AddDays(60),
                    ToDate = DateTime.Now.AddDays(62),
                    Image = GenerateRandomImage(),
                    CreatedBy = "System"
                }
            };

            events.AddRange(orgEvents);
        }

        _context.Events.AddRange(events);
        await _context.SaveChangesAsync();
    }

    private static (string FirstName, string MiddleName, string LastName, string Gender, string? SpouseName, DateOnly DateOfBirth, DateOnly? DateOfMarriage, DateOnly? SpouseDOB, string Occupation, string BusinessName, string Hobby, string Skill)[] GetSampleMemberData()
    {
        return new[]
        {
            ("Rajesh", "Kumar", "Sharma", "Male", "Priya Sharma", new DateOnly(1985, 3, 15), new DateOnly(2010, 12, 5), new DateOnly(1987, 8, 20), "Business Owner", "Sharma Enterprises", "Reading", "Leadership"),
            ("Priya", "", "Gupta", "Female", "Amit Gupta", new DateOnly(1990, 7, 22), new DateOnly(2015, 2, 14), new DateOnly(1988, 4, 10), "Teacher", "Gupta Coaching Center", "Painting", "Teaching"),
            ("Amit", "Singh", "Verma", "Male", "Neha Verma", new DateOnly(1982, 11, 8), new DateOnly(2008, 5, 25), new DateOnly(1985, 1, 30), "Trader", "Verma Trading Co.", "Cricket", "Marketing"),
            ("Neha", "", "Agarwal", "Female", (string?)null, new DateOnly(1992, 9, 12), (DateOnly?)null, (DateOnly?)null, "Software Engineer", "Tech Solutions", "Dancing", "Programming"),
            ("Suresh", "Chand", "Jain", "Male", "Sunita Jain", new DateOnly(1978, 6, 3), new DateOnly(2005, 11, 18), new DateOnly(1980, 3, 25), "Jeweler", "Jain Jewellers", "Music", "Craftsmanship"),
            ("Sunita", "", "Bansal", "Female", "Rakesh Bansal", new DateOnly(1983, 12, 17), new DateOnly(2012, 4, 8), new DateOnly(1981, 7, 14), "Fashion Designer", "Bansal Designs", "Cooking", "Designing"),
            ("Vikram", "", "Chopra", "Male", (string?)null, new DateOnly(1987, 2, 28), (DateOnly?)null, (DateOnly?)null, "Restaurant Owner", "Chopra Foods", "Travel", "Culinary Arts"),
            ("Pooja", "Devi", "Mittal", "Female", "Sanjay Mittal", new DateOnly(1989, 5, 7), new DateOnly(2014, 9, 21), new DateOnly(1986, 10, 5), "Textile Business", "Mittal Fabrics", "Yoga", "Business Management"),
            ("Sanjay", "", "Kapoor", "Male", "Aarti Kapoor", new DateOnly(1984, 8, 19), new DateOnly(2011, 1, 15), new DateOnly(1986, 6, 12), "Electronics Shop", "Kapoor Electronics", "Photography", "Technology"),
            ("Aarti", "", "Malhotra", "Female", (string?)null, new DateOnly(1991, 4, 25), (DateOnly?)null, (DateOnly?)null, "Interior Designer", "Malhotra Interiors", "Gardening", "Interior Design"),
            ("Deepak", "Kumar", "Singhal", "Male", "Kavita Singhal", new DateOnly(1980, 10, 11), new DateOnly(2007, 6, 30), new DateOnly(1982, 9, 8), "Pharmacy Owner", "Singhal Medical", "Chess", "Healthcare"),
            ("Kavita", "", "Goyal", "Female", "Rahul Goyal", new DateOnly(1988, 1, 16), new DateOnly(2013, 8, 12), new DateOnly(1985, 11, 22), "Clothing Store", "Goyal Fashion", "Singing", "Fashion"),
            ("Rahul", "", "Tiwari", "Male", (string?)null, new DateOnly(1993, 3, 9), (DateOnly?)null, (DateOnly?)null, "IT Professional", "Tiwari Tech", "Gaming", "Software Development"),
            ("Meera", "Devi", "Saxena", "Female", "Vinod Saxena", new DateOnly(1986, 7, 4), new DateOnly(2009, 10, 27), new DateOnly(1983, 5, 15), "Handicrafts", "Saxena Crafts", "Knitting", "Handicrafts"),
            ("Vinod", "", "Pandey", "Male", "Meena Pandey", new DateOnly(1981, 12, 23), new DateOnly(2006, 3, 19), new DateOnly(1984, 8, 7), "Sweet Shop", "Pandey Sweets", "Cricket", "Confectionery"),
            ("Anita", "", "Rastogi", "Female", (string?)null, new DateOnly(1994, 6, 18), (DateOnly?)null, (DateOnly?)null, "Beauty Parlor", "Rastogi Beauty", "Fashion", "Cosmetology"),
            ("Manoj", "Kumar", "Dixit", "Male", "Sushma Dixit", new DateOnly(1979, 9, 14), new DateOnly(2004, 12, 11), new DateOnly(1981, 2, 28), "Hardware Store", "Dixit Hardware", "Cycling", "Business"),
            ("Sushma", "", "Bhargava", "Female", "Ashok Bhargava", new DateOnly(1985, 11, 26), new DateOnly(2010, 7, 23), new DateOnly(1982, 4, 17), "Grocery Store", "Bhargava General Store", "Reading", "Customer Service"),
            ("Ashok", "", "Chaturvedi", "Male", (string?)null, new DateOnly(1976, 5, 8), (DateOnly?)null, (DateOnly?)null, "Property Dealer", "Chaturvedi Properties", "Politics", "Real Estate"),
            ("Geeta", "Devi", "Kulshrestha", "Female", "Mahesh Kulshrestha", new DateOnly(1983, 8, 13), new DateOnly(2008, 2, 6), new DateOnly(1980, 12, 3), "Catering Service", "Kulshrestha Caterers", "Cooking", "Event Management")
        };
    }

    private static string GetRandomStreet()
    {
        var streets = new[] { "Gandhi Road", "Nehru Street", "MG Road", "Station Road", "Civil Lines", "Sadar Bazaar", "Mall Road", "Court Road", "Hospital Road", "School Street" };
        return streets[new Random().Next(streets.Length)];
    }

    private static (string Name, string Description) GetRandomBusinessInfo()
    {
        var businesses = new[]
        {
            ("Modern Electronics", "Latest electronic gadgets and appliances with excellent after-sales service"),
            ("Fashion Hub", "Trendy clothing and accessories for men, women, and children"),
            ("Spice Garden Restaurant", "Authentic Indian cuisine with traditional recipes and modern presentation"),
            ("Golden Jewellers", "Exquisite gold and diamond jewelry with certified quality"),
            ("Health Plus Pharmacy", "Complete healthcare solutions with qualified pharmacist consultation"),
            ("Tech Solutions", "Software development and IT consulting services for businesses"),
            ("Craft Corner", "Handmade handicrafts and traditional art pieces"),
            ("Sweet Treats", "Traditional sweets and modern confectionery items"),
            ("Beauty Bliss Salon", "Professional beauty and wellness services with latest techniques"),
            ("Home Essentials", "Complete home and kitchen solutions under one roof")
        };

        return businesses[new Random().Next(businesses.Length)];
    }

    private async Task SeedUsersForExistingMembersAsync()
    {
        try
        {
            // Check if users already exist
            if (await _context.Users.AnyAsync())
            {
                _logger.LogInformation("Users already exist. Skipping user seeding.");
                return;
            }

            _logger.LogInformation("Starting user seeding for existing members...");

            // Get all members without users
            var membersWithoutUsers = await _context.Members
                .Where(m => !_context.Users.Any(u => u.MemberId == m.Id))
                .ToListAsync();

            if (!membersWithoutUsers.Any())
            {
                _logger.LogInformation("All members already have user accounts.");
                return;
            }

            // Get default user type (Member)
            var memberUserType = await _context.UserTypes
                .FirstOrDefaultAsync(ut => ut.Name == "Member");

            if (memberUserType == null)
            {
                _logger.LogError("Member user type not found. Cannot create users.");
                return;
            }

            var users = new List<User>();

            foreach (var member in membersWithoutUsers)
            {
                var hashedPassword = _passwordService.HashPassword("123", out var salt);

                // Use email as username, fallback to phone if email not available
                var username = !string.IsNullOrEmpty(member.Email) ? member.Email : member.Phone;

                var user = new User
                {
                    Name = member.Name,
                    Username = username,
                    Phone = member.Phone,
                    Email = member.Email,
                    MemberId = member.Id,
                    UserTypeId = memberUserType.Id,
                    PasswordHash = hashedPassword,
                    PasswordSalt = salt,
                    MustChangePassword = false,
                    IsUsingAutoPassword = true,
                    CreatedBy = "System"
                };

                users.Add(user);
            }

            _context.Users.AddRange(users);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Successfully created {users.Count} user accounts for existing members.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while seeding users for existing members");
            throw;
        }
    }

    private static byte[] GenerateRandomImage()
    {
        // Generate a small placeholder image (simulating AI-generated photos)
        var random = new Random();
        var imageSize = 1024; // 1KB placeholder
        var imageData = new byte[imageSize];
        random.NextBytes(imageData);
        return imageData;
    }
}