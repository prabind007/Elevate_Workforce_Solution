using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Elevate_Workforce_Solution.EntityModel;

namespace Elevate_Workforce_Solution.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationIdentityUser>
    {
        // IMPORTANT: These values must be static. Do not use Guid.NewGuid() or PasswordHasher
        // inside HasData(), because EF Core treats changing seed values as pending model changes.
        private const string SuperAdminRoleId = "955d43a6-c1ec-4d9d-addd-26c0bc93b90d";
        private const string VendorRoleId = "611b2ad5-6800-499a-b391-a35e39fd0d8a";
        private const string SuperAdminUserId = "250b7a2c-c731-4b19-87d7-1059e721bd47";
        private const string SuperAdminConcurrencyStamp = "f0f2d968-900c-4f17-b15a-cb00bc82ee3e";
        private const string SuperAdminSecurityStamp = "fbc07dba-fa7d-41e3-b964-2786d34f9e35";
        private const string SuperAdminPasswordHash = "AQAAAAIAAYagAAAAEJClfrD25VSql1DKeazBiBt5vGYicZTYq8XgBI3vhbtVWoXEV9WaZRIvWmP8O1Uw1A==";

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Organization> Organization { get; set; }
        public DbSet<VendorOrganization> VendorOrganization { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<JobDescription> JobDescription { get; set; }
        public DbSet<JobApplication> JobApplication { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<JobApplication>()
                .HasOne(a => a.JobDescription)
                .WithMany()
                .HasForeignKey(a => a.JobDescriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            SeedRoles(builder);
            SeedUsers(builder);
            SeedUserRoles(builder);
        }

        private static void SeedUsers(ModelBuilder builder)
        {
            builder.Entity<ApplicationIdentityUser>().HasData(
                new ApplicationIdentityUser
                {
                    Id = SuperAdminUserId,
                    UserName = "prabindsah@gmail.com",
                    NormalizedUserName = "PRABINDSAH@GMAIL.COM",
                    Email = "prabindsah@gmail.com",
                    NormalizedEmail = "PRABINDSAH@GMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = SuperAdminPasswordHash,
                    SecurityStamp = SuperAdminSecurityStamp,
                    ConcurrencyStamp = SuperAdminConcurrencyStamp,
                    PhoneNumber = null,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnd = null,
                    LockoutEnabled = false,
                    AccessFailedCount = 0,
                    OrgId = null
                });
        }

        private static void SeedRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = SuperAdminRoleId,
                    Name = "SuperAdmin",
                    NormalizedName = "SUPERADMIN",
                    ConcurrencyStamp = "1"
                },
                new IdentityRole
                {
                    Id = VendorRoleId,
                    Name = "Vendor",
                    NormalizedName = "VENDOR",
                    ConcurrencyStamp = "2"
                });
        }

        private static void SeedUserRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = SuperAdminRoleId,
                    UserId = SuperAdminUserId
                });
        }
    }
}
