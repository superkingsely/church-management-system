
using Microsoft.EntityFrameworkCore;

namespace infrastructure.src.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
}
