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

    var app = builder.Build();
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