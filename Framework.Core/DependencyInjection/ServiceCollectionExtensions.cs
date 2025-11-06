using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Framework.Core.Configuration;
using Framework.Core.DriverManagement;
using Framework.Core.Logging;
using Framework.Core.Reporting;
using Framework.Core.Telemetry;

namespace Framework.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFrameworkCore(this IServiceCollection services, IConfiguration? configuration = null)
    {
        // Configuration
        if (configuration == null)
        {
            configuration = Framework.Core.Configuration.ConfigurationManager.BuildConfiguration();
        }
        
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<Framework.Core.Configuration.ConfigurationManager>();
        
        // Bind framework configuration
        var frameworkConfig = new FrameworkConfiguration();
        configuration.GetSection("Framework").Bind(frameworkConfig);
        services.AddSingleton(frameworkConfig);

        // Logging
        var loggingSettings = frameworkConfig.Logging;
        var serilogLogger = SerilogConfiguration.ConfigureSerilog(loggingSettings);
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(serilogLogger);
        });
        
        services.AddSingleton<IFrameworkLogger, FrameworkLogger>();

        // HTTP Client
        services.AddHttpClient();

        // Driver Management
        services.AddSingleton<IDriverFactory, DriverFactory>();
        services.AddScoped<IDriverManager, DriverManager>();

        // Reporting
        var reportingSettings = frameworkConfig.Reporting;
        
        if (reportingSettings.AzureDevOps.Enabled)
        {
            services.AddSingleton<IAzureDevOpsReporter>(provider =>
            {
                var logger = provider.GetRequiredService<IFrameworkLogger>();
                return new AzureDevOpsReporter(reportingSettings.AzureDevOps);
            });
        }
        
        if (reportingSettings.ExtentReports.Enabled)
        {
            services.AddSingleton<IExtentReporter>(provider =>
            {
                var logger = provider.GetRequiredService<IFrameworkLogger>();
                return new ExtentReporter(reportingSettings.ExtentReports, logger);
            });
        }

        services.AddSingleton<ReportingManager>(provider =>
        {
            var logger = provider.GetRequiredService<IFrameworkLogger>();
            var adoReporter = provider.GetService<IAzureDevOpsReporter>();
            var extentReporter = provider.GetService<IExtentReporter>();
            return new ReportingManager(reportingSettings, logger, adoReporter, extentReporter);
        });

        // Telemetry
        var telemetrySettings = frameworkConfig.Telemetry;
        if (telemetrySettings.Enabled)
        {
            switch (telemetrySettings.Provider)
            {
                case TelemetryProvider.Http:
                    services.AddSingleton<ITelemetryService>(provider =>
                    {
                        var logger = provider.GetRequiredService<IFrameworkLogger>();
                        var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
                        var httpClient = httpClientFactory.CreateClient();
                        if (!string.IsNullOrEmpty(telemetrySettings.EndpointUrl))
                        {
                            httpClient.BaseAddress = new Uri(telemetrySettings.EndpointUrl);
                        }
                        return new HttpTelemetryService(telemetrySettings, logger, httpClient);
                    });
                    break;
                case TelemetryProvider.File:
                    services.AddSingleton<ITelemetryService>(provider =>
                    {
                        var logger = provider.GetRequiredService<IFrameworkLogger>();
                        return new FileTelemetryService(telemetrySettings, logger);
                    });
                    break;
                case TelemetryProvider.Console:
                    services.AddSingleton<ITelemetryService>(provider =>
                    {
                        var logger = provider.GetRequiredService<IFrameworkLogger>();
                        return new ConsoleTelemetryService(telemetrySettings, logger);
                    });
                    break;
            }

            services.AddSingleton<TelemetryCollector>(provider =>
            {
                var logger = provider.GetRequiredService<IFrameworkLogger>();
                var telemetryService = provider.GetService<ITelemetryService>();
                return new TelemetryCollector(telemetryService, telemetrySettings, logger);
            });
        }
        else
        {
            // Register null implementation when disabled
            services.AddSingleton<TelemetryCollector>(provider =>
            {
                var logger = provider.GetRequiredService<IFrameworkLogger>();
                return new TelemetryCollector(null, telemetrySettings, logger);
            });
        }

        return services;
    }
}

