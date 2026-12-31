
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class PostgresDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Database=CjCmsMigrations;Username=postgres;Password=not-used",
            options =>
                options.MigrationsAssembly(
                    "infrastructure.Migrations.Postgres"
                )
        );

        return new ApplicationDbContext(
            optionsBuilder.Options,
            new MigrationCurrentUserService()
        );
    }

    private sealed class MigrationCurrentUserService
        : ICurrentUserService
    {
        public Guid? UserId => null;
    }
}
