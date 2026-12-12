
using domain.src.Entities;
using infrastructure.src.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class TestController(ApplicationDbContext context) : ControllerBase
{
    // Test PostgreSQL connection
    [HttpGet("database")]
    public async Task<IActionResult> TestDatabaseConnection()
    {
        try
        {
            var canConnect = await context.Database.CanConnectAsync();

            if (!canConnect)
            {
                return StatusCode(500, new
                {
                    message = "Could not connect to PostgreSQL."
                });
            }

            return Ok(new
            {
                message = "Successfully connected to PostgreSQL!",
                database = context.Database.GetDbConnection().Database
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Database connection failed.",
                error = ex.Message
            });
        }
    }

    // Create a test church to verify creation audit fields
    [HttpPost("audit-test")]
    public async Task<IActionResult> CreateAuditTest()
    {
        var church = new Church
        {
            Name = "Audit Test Church",
            Slug = $"audit-test-{Guid.NewGuid():N}",
            Description = "Testing automatic audit tracking."
        };

        context.Churches.Add(church);

        await context.SaveChangesAsync();

        return Ok(new
        {
            message = "Church created successfully.",
            church.Id,
            church.Name,
            church.CreatedAt,
            church.CreatedBy
        });
    }

    // Update the test church to verify modification audit fields
    [HttpPut("audit-test/{id:guid}")]
    public async Task<IActionResult> UpdateAuditTest(Guid id)
    {
        var church = await context.Churches
            .FirstOrDefaultAsync(c => c.Id == id);

        if (church is null)
        {
            return NotFound(new
            {
                message = "Test church not found."
            });
        }

        // Keep the original creation audit values for comparison.
        var originalCreatedAt = church.CreatedAt;
        var originalCreatedBy = church.CreatedBy;

        church.Description = "Audit tracking update tested successfully.";

        await context.SaveChangesAsync();

        return Ok(new
        {
            message = "Church updated successfully.",

            church.Id,
            church.Name,

            // Original creation information
            OriginalCreatedAt = originalCreatedAt,
            CurrentCreatedAt = church.CreatedAt,

            OriginalCreatedBy = originalCreatedBy,
            CurrentCreatedBy = church.CreatedBy,

            // Modification information
            church.LastModifiedAt,
            church.LastModifiedBy
        });
    }
}
