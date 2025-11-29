using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Siga.Modules.AccessControl.Infrastructure;
using Hangfire;
using Hangfire.MemoryStorage;
using Siga.Modules.AccessControl.Application.Interfaces;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                // Register the AccessControl module
                services.AddAccessControlModule(hostContext.Configuration);

                // Configure Hangfire
                services.AddHangfire(config => config.UseMemoryStorage());
                services.AddHangfireServer();

                // Add the hosted service to start Hangfire and schedule jobs
                services.AddHostedService<HangfireJobScheduler>();
            });
}

public class HangfireJobScheduler : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    public HangfireJobScheduler(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
            recurringJobManager.AddOrUpdate<IUserDeactivationService>(
                "user-deactivation-job",
                service => service.DeactivateUsersAsync(),
                Cron.Daily); // Run once a day
        }
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
