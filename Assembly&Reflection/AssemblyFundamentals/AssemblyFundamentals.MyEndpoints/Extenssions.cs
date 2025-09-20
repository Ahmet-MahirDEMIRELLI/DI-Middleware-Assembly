using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AssemblyFundamentals.MyEndpoints;
public static class Extenssions
{
    public static void AddMyEndpoints(this IServiceCollection services)
    {
        var types = Assembly
            .GetCallingAssembly()
            .GetTypes()
            .Where(t => typeof(IEndpoint).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract);

        foreach (var type in types)
        {
            services.AddTransient(typeof(IEndpoint), type);
        }
    }

    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        var modules = app.ServiceProvider.GetServices<IEndpoint>();
        foreach (var module in modules)
        {
            module.MapEndpoints(app);
        }
    }
}
