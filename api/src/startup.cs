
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
        app.MapControllers();
    }
}