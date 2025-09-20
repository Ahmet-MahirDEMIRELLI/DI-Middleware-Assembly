using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace DependencyInjection.Infrastructure;
public static class ServiceRegistrar
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // services.AddScoped<IProductService, ProductService>();

        services.Scan(action => action
        .FromAssemblies(typeof(ServiceRegistrar).Assembly)
        .AddClasses(publicOnly: false)
        .UsingRegistrationStrategy(RegistrationStrategy.Skip)  // Dependency Injection yapılmış class'ları bi daha yapmaz
        .AsImplementedInterfaces()
        .WithScopedLifetime()
        );

        return services;
    }
}
