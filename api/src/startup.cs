
using api.src.Features.Users.Services;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

public static class Startup
{
    public static void AddAppservices(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
         ));
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
    }

    public static void AddAppPipline(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "CJ CMS api"));
        app.MapControllers();
    }
}