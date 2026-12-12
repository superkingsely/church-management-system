
using api.src.Auth.Password;
using api.src.Features.Registration.RegisterSuperAdmin;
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
        var connectionstring= builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionstring))
        {
            throw new InvalidOperationException(
                "Database connection string 'DefaultConnection' was not found."
            );
        }
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(connectionstring ));
        
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<RegisterSuperAdminHandler>();
    }

    public static void AddAppPipline(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "CJ CMS api"));
        app.MapControllers();
    }
}