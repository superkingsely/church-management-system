
using System.Text;
using api.src.Auth.Jwt.Interfaces;
using api.src.Auth.Jwt.Services;
using api.src.Auth.Jwt.Settings;
using api.src.Auth.Login;
using api.src.Auth.Me;
using api.src.Auth.Password;
using api.src.Auth.RefreshTokens.handler;
using api.src.Auth.RefreshTokens.Services;
using api.src.Auth.Register.RegisterUser;
using api.src.Features.Churches.ActivateBranch;
using api.src.Features.Churches.ActivateChurch;
using api.src.Features.Churches.ApproveMembership;
using api.src.Features.Churches.CreateBranch;
using api.src.Features.Churches.GetActiveMembers;
using api.src.Features.Churches.GetChurches;
using api.src.Features.Churches.GetPendingChurches;
using api.src.Features.Churches.GetPendingMemberships;
using api.src.Features.Churches.RegisterHeadquarters;
using api.src.Features.Dashboard.GetPlatformStatistics;
using api.src.Features.Registration.RegisterSuperAdmin;
using api.src.Features.Users.GetUsers;
using api.src.Features.Users.Services;
using infrastructure.src.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

public static class Startup
{
    public static void AddAppservices(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.Services
     .AddControllers()
     .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.Converters.Add(
             new System.Text.Json.Serialization.JsonStringEnumConverter());
     });


        // Database provider configuration
        var databaseProvider = builder.Configuration["DatabaseProvider"]
            ?? "Sqlite";

        var connectionStringName = databaseProvider.Equals(
            "Postgres",
            StringComparison.OrdinalIgnoreCase)
                ? "PostgresConnection"
                : "DefaultConnection";

        var connectionString = builder.Configuration
            .GetConnectionString(connectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Database connection string '{connectionStringName}' was not found."
            );
        }

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (databaseProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString);
            }
            else if (databaseProvider.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
            {
                options.UseNpgsql(connectionString);
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unsupported database provider: {databaseProvider}"
                );
            }
        });

        builder.Services.AddHttpContextAccessor();

        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        builder.Services.AddScoped<RegisterSuperAdminHandler>();
        builder.Services.AddScoped<LoginHandler>();
        builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        builder.Services.AddScoped<RefreshTokenHandler>();
        builder.Services.AddScoped<
    IUserAuthorizationService,
    UserAuthorizationService>();
        builder.Services.AddScoped<CreateBranchHandler>();
        builder.Services.AddScoped<GetChurchesHandler>();
        builder.Services.AddScoped<ActivateChurchHandler>();
        builder.Services.AddScoped<ActivateBranchHandler>();
        builder.Services.AddScoped<RegisterUserHandler>();
        builder.Services.AddScoped<ApproveMembershipHandler>();
        builder.Services.AddScoped<GetPendingMembershipsHandler>();
        builder.Services.AddScoped<GetActiveMembersHandler>();
        builder.Services.AddScoped<RegisterHeadquartersHandler>();
        builder.Services.AddScoped<MeHandler>();
        builder.Services.AddScoped<GetPlatformStatisticsHandler>();
        builder.Services.AddScoped<GetPendingChurchesHandler>();
        builder.Services.AddScoped<GetUsersHandler>();

        var jwtSettings = builder.Configuration
    .GetSection(JwtSettings.SectionName)
    .Get<JwtSettings>();

        if (jwtSettings is null ||
            string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
            string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
            string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
            Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < 32 ||
            jwtSettings.AccessTokenExpirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "JWT configuration is missing or invalid."
            );
        }

        builder.Services.Configure<JwtSettings>(
        builder.Configuration.GetSection(JwtSettings.SectionName));

        builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

        builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
            ),

            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

        builder.Services.AddAuthorization();
    }

    public static void AddAppPipline(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "CJ CMS api"));
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }
}