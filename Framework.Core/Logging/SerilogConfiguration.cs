using Serilog;
using Serilog.Events;
using Framework.Core.Configuration;

namespace Framework.Core.Logging;

public static class SerilogConfiguration
{
    public static Serilog.ILogger ConfigureSerilog(LoggingSettings settings)
    {
        var loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Is(ParseLogLevel(settings.MinimumLevel));

        foreach (var writeTo in settings.WriteTo)
        {
            switch (writeTo.Name.ToLower())
            {
                case "file":
                    var path = writeTo.Args.ContainsKey("path") 
                        ? writeTo.Args["path"].ToString() 
                        : "logs/test-execution-.log";
                    var rollingInterval = writeTo.Args.ContainsKey("rollingInterval") 
                        ? Enum.Parse<RollingInterval>(writeTo.Args["rollingInterval"].ToString() ?? "Day") 
                        : RollingInterval.Day;
                    
                    loggerConfiguration.WriteTo.File(
                        path,
                        rollingInterval: rollingInterval);
                    break;

                case "console":
                    loggerConfiguration.WriteTo.Console();
                    break;
            }
        }

        return loggerConfiguration.CreateLogger();
    }

    private static LogEventLevel ParseLogLevel(string level)
    {
        return level.ToUpper() switch
        {
            "VERBOSE" => LogEventLevel.Verbose,
            "DEBUG" => LogEventLevel.Debug,
            "INFORMATION" or "INFO" => LogEventLevel.Information,
            "WARNING" or "WARN" => LogEventLevel.Warning,
            "ERROR" => LogEventLevel.Error,
            "FATAL" => LogEventLevel.Fatal,
            _ => LogEventLevel.Information
        };
    }
}

