
using infrastructure.src.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class TestController(ApplicationDbContext context) : ControllerBase
{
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
}
