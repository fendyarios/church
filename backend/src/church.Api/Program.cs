using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.Async(logger => logger.Console(new JsonFormatter(renderMessage: true)))
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    
    builder.Host.UseSerilog();
    builder.Host.ConfigureServices((_, services) =>
    {
        services.AddOptions<ServiceProviderOptions>()
            .Configure(options =>
            {
                options.ValidateScopes = true;
                options.ValidateOnBuild = true;
            });
    });

    builder.Services.AddOpenApi();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    var summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    app.MapGet("/weatherforecast",
            () =>
            {
                return Enumerable.Range(1, 5).Select(_ => 32 + (int)(Random.Shared.Next(-20, 55) / 0.5556)).ToArray();
            })
        .WithName("GetWeatherForecast");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}