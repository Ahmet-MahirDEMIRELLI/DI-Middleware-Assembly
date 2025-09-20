
namespace DependencyInjection.WebApplication;

// BackgroundService singleton
// Scope yaşam döngüsünde olan yapıyı alamaz
// aracı olarak IServiceScopeFactory kullanılır
public class LogBackgroundService(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (var scope = serviceScopeFactory.CreateScope())
        {
            var b = scope.ServiceProvider.GetRequiredService<Builder>();
            b.BuildHouse();
        }

        return Task.CompletedTask;
    }
}
