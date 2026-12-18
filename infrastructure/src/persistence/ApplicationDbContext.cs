
using domain.src.Common;
using domain.src.Entities;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.src.Persistence;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,ICurrentUserService currentUserService)
    : DbContext(options)
{
    public DbSet<Church> Churches => Set<Church>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserChurch> UserChurches => Set<UserChurch>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<MembershipTransfer> MembershipTransfers
    => Set<MembershipTransfer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }

    // Synchronous save
    public override int SaveChanges(
        bool acceptAllChangesOnSuccess)
    {
        ApplyAuditInformation();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    // Asynchronous save
    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();

        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    private void ApplyAuditInformation()
    {
        var currentTime = DateTimeOffset.UtcNow;
        var currentUserId=currentUserService.UserId;

        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = currentTime;
                entry.Entity.CreatedBy = currentUserId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.LastModifiedAt = currentTime;
                entry.Entity.LastModifiedBy = currentUserId;

                // Protect original creation information.
                entry.Property(e => e.CreatedAt).IsModified = false;
                entry.Property(e => e.CreatedBy).IsModified = false;
            }
        }
    }
}
