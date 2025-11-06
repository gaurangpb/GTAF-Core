using Microsoft.Extensions.DependencyInjection;

namespace Framework.Core.DependencyInjection;

public static class FrameworkServiceProvider
{
    private static IServiceProvider? _serviceProvider;

    public static IServiceProvider ServiceProvider
    {
        get
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException("Service provider has not been initialized. Call Initialize first.");
            }
            return _serviceProvider;
        }
    }

    public static void Initialize(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public static void Initialize(IServiceCollection services)
    {
        _serviceProvider = services.BuildServiceProvider();
    }
}

