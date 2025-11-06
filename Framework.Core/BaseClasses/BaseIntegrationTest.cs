using NUnit.Framework;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Framework.Core.Configuration;
using Framework.Core.DriverManagement;
using Framework.Core.Logging;
using Framework.Core.Reporting;
using System.Net.Http;

namespace Framework.Core.BaseClasses;

public abstract class BaseIntegrationTest : BaseUITest
{
    protected HttpClient HttpClient { get; private set; } = null!;

    [OneTimeSetUp]
    public override void FrameworkInitialization()
    {
        // Call base initialization
        base.FrameworkInitialization();

        // Add HTTP client for API testing
        var httpClientFactory = _serviceProvider!.GetRequiredService<IHttpClientFactory>();
        HttpClient = httpClientFactory.CreateClient();

        Logger.LogInformation("Integration Test Framework initialization completed (UI + API)");
    }

    [SetUp]
    public override void TestInitialization()
    {
        // Call base TestInitialization which sets up the driver and context
        base.TestInitialization();

        // Ensure DriverContext is set in PageContextProvider for async test scenarios
        // This is important because async/await can cause execution to continue on different threads
        // The base method already sets it, but we ensure it's set here as well for consistency
        if (DriverContext != null)
        {
            PageContextProvider.SetDriverContext(DriverContext);
            PageContextProvider.SetConfiguration(Configuration);
        }
    }

    /// <summary>
    /// Ensures DriverContext is available in PageContextProvider for the current thread.
    /// Call this method after await operations in async tests that use UI components.
    /// This is necessary because async/await can cause execution to continue on different threads,
    /// and ThreadLocal values from PageContextProvider are thread-specific.
    /// </summary>
    protected void EnsureDriverContext()
    {
        if (DriverContext != null)
        {
            // Always restore context after async operations to handle thread switching
            PageContextProvider.SetDriverContext(DriverContext);
            PageContextProvider.SetConfiguration(Configuration);
        }
    }

    [OneTimeTearDown]
    public override void FrameworkCleanup()
    {
        try
        {
            HttpClient?.Dispose();
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error disposing HTTP client: {ex.Message}", ex);
        }
        finally
        {
            base.FrameworkCleanup();
        }
    }
}

