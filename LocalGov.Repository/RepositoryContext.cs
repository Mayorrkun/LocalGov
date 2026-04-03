using LocalGov.Entities.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository
{
    public class RepositoryContext : IdentityDbContext<User,Role,string>

    {
        public RepositoryContext(DbContextOptions<RepositoryContext> options) : base(options) { }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Audit> Audits { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //User -> Company relationship
            builder.Entity<User>(e =>
            {
                e.HasOne(u => u.Company)
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.CompanyId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<User>()
    .Property(c => c.CreatedAt)
    .HasDefaultValueSql("GETUTCDATE()");


            //Company DateTime
            builder.Entity<Company>()
    .Property(c => c.CreatedAt)
    .HasDefaultValueSql("GETUTCDATE()");

            //Audit DateTime
            builder.Entity<Audit>()
    .Property(c => c.Timestamp)
    .HasDefaultValueSql("GETUTCDATE()");

            //Seed roles
         

            builder.Entity<Role>().HasData(
                new Role
                {
                    Id = "1",
                    Name = "SuperAdmin",
                    NormalizedName = "SUPERADMIN",
                    Description = "Full platform access",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Role
                {
                    Id = "2",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    Description = "Platform Admin",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Role
                {
                    Id = "3",
                    Name = "Staff",
                    NormalizedName = "STAFF",
                    Description = "Company Staff",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Role
                {
                    Id = "4",
                    Name = "User",
                    NormalizedName = "USER",
                    Description = "General User",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Role
                {
                    Id = "5",
                    Name = "Visitor",
                    NormalizedName = "VISITOR",
                    Description = "Visitor",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
                );
        }
    }
}
