
using Scalar.AspNetCore;

public static class Startup
{
    public static void AddAppservices(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();
    }

    public static void AddAppPipline(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
        app.UseSwaggerUI(options=>options.SwaggerEndpoint("/openapi/v1.json","CJ CMS api"));
        app.MapControllers();
    }
}