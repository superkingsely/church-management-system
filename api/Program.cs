
try
{
    var builder=WebApplication.CreateBuilder(args);
        builder.AddAppservices();
    var app=builder.Build();
        app.AddAppPipline();
    app.Run();
}
catch (System.Exception ex)
{
    Console.WriteLine($"okay from program.cs error == {ex.Message}");   
    throw;
}