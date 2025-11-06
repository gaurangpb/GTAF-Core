using Microsoft.Extensions.Configuration;

namespace Framework.Core.Configuration;

public class ConfigurationManager
{
    private readonly IConfiguration _configuration;
    private FrameworkConfiguration? _frameworkConfig;

    public ConfigurationManager(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public FrameworkConfiguration FrameworkConfig
    {
        get
        {
            if (_frameworkConfig == null)
            {
                _frameworkConfig = new FrameworkConfiguration();
                _configuration.GetSection("Framework").Bind(_frameworkConfig);
            }
            return _frameworkConfig;
        }
    }

    public IConfiguration Configuration => _configuration;

    public static IConfiguration BuildConfiguration(string? environment = null)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        if (!string.IsNullOrEmpty(environment))
        {
            builder.AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true);
        }

        // Environment variables override JSON
        builder.AddEnvironmentVariables();

        return builder.Build();
    }
}

