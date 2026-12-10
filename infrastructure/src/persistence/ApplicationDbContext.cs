
using domain.src.Entities;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.src.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Church> Churches => Set<Church>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserChurch> UserChurches => Set<UserChurch>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Store enums as strings instead of integers.
        modelBuilder.Entity<Church>()
            .Property(c => c.Status)
            .HasConversion<string>();

        modelBuilder.Entity<UserChurch>()
            .Property(uc => uc.Status)
            .HasConversion<string>();
    }
}
