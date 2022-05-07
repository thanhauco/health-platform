public class ReminderService : BackgroundService
{
    private readonly IServiceProvider _services;

    public ReminderService(IServiceProvider services)
    {
        _services = services;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Check for upcoming appointments and publish events
            await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
        }
    }
}