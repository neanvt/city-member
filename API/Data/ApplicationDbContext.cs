using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<City> Cities { get; set; }
    public DbSet<Organisation> Organisations { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserType> UserTypes { get; set; }
    public DbSet<Business> Businesses { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Designation> Designations { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<MemberOrganisation> MemberOrganisations { get; set; }
    public DbSet<MemberDesignationRelation> MemberDesignationRelations { get; set; }
    public DbSet<PasswordReset> PasswordResets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Member entity
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Phone).IsUnique();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.Phone).IsRequired();
            entity.Property(e => e.FirstName).IsRequired();
            entity.Property(e => e.LastName).IsRequired();
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.WhatsApp).IsRequired();
            entity.Property(e => e.Occupation).IsRequired();
        });

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Username).IsRequired();
            entity.Property(e => e.Phone).IsRequired();
            entity.Property(e => e.Email).IsRequired();

            // One-to-one relationship between User and Member
            entity.HasOne(e => e.Member)
                  .WithOne(m => m.User)
                  .HasForeignKey<User>(e => e.MemberId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.UserType)
                  .WithMany()
                  .HasForeignKey(e => e.UserTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure MemberOrganisation junction table
        modelBuilder.Entity<MemberOrganisation>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Composite unique index to prevent duplicate member-organization pairs
            entity.HasIndex(e => new { e.MemberId, e.OrganisationId }).IsUnique();

            entity.HasOne(e => e.Member)
                  .WithMany(m => m.MemberOrganisations)
                  .HasForeignKey(e => e.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Organisation)
                  .WithMany(o => o.MemberOrganisations)
                  .HasForeignKey(e => e.OrganisationId)
                  .OnDelete(DeleteBehavior.Cascade);

        });

        // Configure Business entity
        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.AboutBusiness).IsRequired();
            entity.Property(e => e.Phone).IsRequired();

            entity.HasOne(e => e.Member)
                  .WithMany(m => m.Businesses)
                  .HasForeignKey(e => e.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure MemberDesignationRelation
        modelBuilder.Entity<MemberDesignationRelation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Member)
                  .WithMany()
                  .HasForeignKey(e => e.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Designation)
                  .WithMany()
                  .HasForeignKey(e => e.DesignationId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Session)
                  .WithMany()
                  .HasForeignKey(e => e.SessionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Organisation entity
        modelBuilder.Entity<Organisation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure City entity
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.State).IsRequired();
            entity.Property(e => e.Country).IsRequired();
        });

        // Configure Event entity
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.Description).IsRequired();
        });

        // Configure Designation entity
        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure Session entity
        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SessionYears).IsRequired();
            entity.Property(e => e.ShortSession).IsRequired();
        });

        // Configure UserType entity
        modelBuilder.Entity<UserType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure PasswordReset entity
        modelBuilder.Entity<PasswordReset>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).IsRequired();
            entity.Property(e => e.Type).IsRequired();

            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Cities (2 cities as requested)
        modelBuilder.Entity<City>().HasData(
            new City { Id = 1, Name = "Mathura", State = "Uttar Pradesh", Country = "India", Sequence = 1, Description = "Birthplace of Lord Krishna", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new City { Id = 2, Name = "Vrindavan", State = "Uttar Pradesh", Country = "India", Sequence = 2, Description = "Sacred city of Lord Krishna", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" }
        );

        // Seed Organizations (3 per city = 6 total)
        modelBuilder.Entity<Organisation>().HasData(
            // Mathura Organizations
            new Organisation { Id = 1, RegistrationNumber = "MATH001", Name = "Mathura Business Association", Address = "Krishna Janmabhoomi, Mathura", City = "Mathura", State = "Uttar Pradesh", Country = "India", Pincode = "281001", Phone = "+91-565-2501111", Email = "info@mathurabusiness.org", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Organisation { Id = 2, RegistrationNumber = "MATH002", Name = "Mathura Traders Union", Address = "Holi Gate, Mathura", City = "Mathura", State = "Uttar Pradesh", Country = "India", Pincode = "281002", Phone = "+91-565-2501222", Email = "contact@mathuratraders.org", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Organisation { Id = 3, RegistrationNumber = "MATH003", Name = "Mathura Cultural Society", Address = "Vishram Ghat, Mathura", City = "Mathura", State = "Uttar Pradesh", Country = "India", Pincode = "281003", Phone = "+91-565-2501333", Email = "info@mathuraculture.org", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },

            // Vrindavan Organizations
            new Organisation { Id = 4, RegistrationNumber = "VRIN001", Name = "Vrindavan Heritage Foundation", Address = "Banke Bihari Temple Road", City = "Vrindavan", State = "Uttar Pradesh", Country = "India", Pincode = "281121", Phone = "+91-565-2502111", Email = "info@vrindavanheritage.org", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Organisation { Id = 5, RegistrationNumber = "VRIN002", Name = "Vrindavan Seva Trust", Address = "ISKCON Temple Complex", City = "Vrindavan", State = "Uttar Pradesh", Country = "India", Pincode = "281122", Phone = "+91-565-2502222", Email = "contact@vrindavanseva.org", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Organisation { Id = 6, RegistrationNumber = "VRIN003", Name = "Vrindavan Merchants Guild", Address = "Loi Bazaar, Vrindavan", City = "Vrindavan", State = "Uttar Pradesh", Country = "India", Pincode = "281123", Phone = "+91-565-2502333", Email = "info@vrindavanmerchants.org", IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" }
        );

        // Seed Members (15 per organization = 90 total)
        var memberSeedData = new List<Member>();
        var businessSeedData = new List<Business>();
        var memberOrgSeedData = new List<MemberOrganisation>();

        var firstNames = new[] { "Amit", "Rajesh", "Priya", "Sunita", "Vikash", "Meera", "Ravi", "Kavya", "Suresh", "Pooja", "Rohit", "Neha", "Arjun", "Shreya", "Manoj" };
        var lastNames = new[] { "Sharma", "Gupta", "Agarwal", "Bansal", "Mittal", "Jain", "Goyal", "Singhal", "Mathur", "Tiwari", "Bhargava", "Srivastava", "Verma", "Singh", "Kumar" };
        var occupations = new[] { "Business Owner", "Trader", "Consultant", "Shopkeeper", "Manufacturer", "Wholesaler", "Retailer", "Services Provider", "Contractor", "Distributor" };
        var businessTypes = new[] { "General Store", "Electronics Shop", "Textile Business", "Handicrafts", "Sweets Shop", "Jewelry Store", "Furniture Shop", "Mobile Accessories", "Stationery Store", "Gift Shop", "Hardware Store", "Garments Shop", "Footwear Store", "Books & Stationery", "Medical Store" };

        int memberId = 1;
        int businessId = 1;
        int memberOrgId = 1;

        // Create members for each organization
        for (int orgId = 1; orgId <= 6; orgId++)
        {
            int cityId = orgId <= 3 ? 1 : 2; // Organizations 1-3 are in Mathura (cityId=1), 4-6 are in Vrindavan (cityId=2)

            for (int i = 0; i < 15; i++)
            {
                var firstName = firstNames[i % firstNames.Length];
                var lastName = lastNames[i % lastNames.Length];
                var fullName = $"{firstName} {lastName}";
                var hasSpouse = i % 3 != 0; // About 2/3 have spouses
                var memberType = i == 0 ? "President" : i == 1 ? "Secretary" : i == 2 ? "Treasurer" : "Member";

                var member = new Member
                {
                    Id = memberId,
                    FirstName = firstName,
                    LastName = lastName,
                    Name = fullName,
                    Email = $"{firstName.ToLower()}.{lastName.ToLower()}{memberId}@example.com",
                    Phone = $"+91-{9000000000 + memberId:0000000000}",
                    WhatsApp = $"+91-{9000000000 + memberId:0000000000}",
                    Address = $"Address {memberId}, City Area",
                    City = cityId == 1 ? "Mathura" : "Vrindavan",
                    State = "Uttar Pradesh",
                    Country = "India",
                    Pincode = cityId == 1 ? "281001" : "281121",
                    Occupation = occupations[i % occupations.Length],
                    BusinessName = $"{firstName}'s {businessTypes[i % businessTypes.Length]}",
                    Type = memberType,
                    Gender = i % 2 == 0 ? "Male" : "Female",
                    DateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-25 - (i % 30))),
                    MemberPhoto = null, // Photos will be added later via API
                    SpouseName = hasSpouse ? (i % 2 == 0 ? "Sita Sharma" : "Ram Kumar") : null,
                    SpousePhoto = null, // Photos will be added later via API
                    DateOfMarriage = hasSpouse ? DateOnly.FromDateTime(DateTime.Now.AddYears(-1 - (i % 10))) : null,
                    IsActive = true,
                    CreatedOn = new DateTime(2024, 1, 1),
                    CreatedBy = "System"
                };

                memberSeedData.Add(member);

                // Create business for each member
                var business = new Business
                {
                    Id = businessId,
                    Name = member.BusinessName,
                    MemberId = memberId,
                    AboutBusiness = $"Professional {businessTypes[i % businessTypes.Length]} business providing quality products and services.",
                    Address = member.Address,
                    City = member.City,
                    State = member.State,
                    Country = member.Country,
                    Pincode = member.Pincode,
                    Phone = member.Phone,
                    Email = $"business{businessId}@example.com",
                    IsActive = true,
                    CreatedOn = new DateTime(2024, 1, 1),
                    CreatedBy = "System"
                };

                businessSeedData.Add(business);

                // Create member-organization relationship
                var memberOrg = new MemberOrganisation
                {
                    Id = memberOrgId,
                    MemberId = memberId,
                    OrganisationId = orgId,
                    RegNo = $"REG{orgId:00}{memberId:000}",
                    YearOfRegistration = "2023",
                    IsActive = true,
                    JoinedOn = new DateTime(2024, 1, 1).AddMonths(-i),
                    CreatedBy = "System"
                };

                memberOrgSeedData.Add(memberOrg);

                memberId++;
                businessId++;
                memberOrgId++;
            }
        }

        modelBuilder.Entity<Member>().HasData(memberSeedData);
        modelBuilder.Entity<Business>().HasData(businessSeedData);
        modelBuilder.Entity<MemberOrganisation>().HasData(memberOrgSeedData);

        // Seed Events (1 per organization = 6 total)
        modelBuilder.Entity<Event>().HasData(
            new Event { Id = 1, Title = "Annual Business Conference 2025", Description = "Join us for our annual business conference featuring networking and growth opportunities", FromDate = new DateTime(2025, 3, 1), ToDate = new DateTime(2025, 3, 2), IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Event { Id = 2, Title = "Trade Fair & Exhibition", Description = "Showcase your products at our upcoming trade fair", FromDate = new DateTime(2025, 4, 1), ToDate = new DateTime(2025, 4, 4), IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Event { Id = 3, Title = "Cultural Heritage Celebration", Description = "Celebrate our rich cultural heritage with community events", FromDate = new DateTime(2025, 2, 1), ToDate = new DateTime(2025, 2, 3), IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Event { Id = 4, Title = "Heritage Foundation Annual Meet", Description = "Annual meeting of heritage foundation members", FromDate = new DateTime(2025, 5, 1), ToDate = new DateTime(2025, 5, 2), IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Event { Id = 5, Title = "Seva Trust Community Service", Description = "Community service initiative by Seva Trust", FromDate = new DateTime(2025, 1, 21), ToDate = new DateTime(2025, 1, 22), IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" },
            new Event { Id = 6, Title = "Merchants Guild Business Summit", Description = "Business summit for all merchant guild members", FromDate = new DateTime(2025, 6, 1), ToDate = new DateTime(2025, 6, 3), IsActive = true, CreatedOn = new DateTime(2024, 1, 1), CreatedBy = "System" }
        );
    }
}