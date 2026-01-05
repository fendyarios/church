using Microsoft.Extensions.Logging.Console;

namespace Church.Api;

public static class InitLogger
{
    private static ILogger? _logger;

    public static ILogger Logger
    {
        get
        {
            if (_logger == null)
            {
                using var loggerFactory = LoggerFactory.Create(builder =>
                {
                    builder.SetMinimumLevel(LogLevel.Information);
                    builder.AddSimpleConsole(options =>
                    {
                        options.ColorBehavior = LoggerColorBehavior.Enabled;
                        options.TimestampFormat = "[HH:mm:ss] ";
                    });
                });
                _logger = loggerFactory.CreateLogger(nameof(InitLogger));
            }

            return _logger;
        }
    }
}
