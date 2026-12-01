namespace CourtConnect.Web.Services;

// Runs while the ASP.NET application is running; no reminder can run with the app shut down.
public class BookingWorker(IServiceScopeFactory scopes, IConfiguration config,
    IWebHostEnvironment env, ILogger<BookingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (!stoppingToken.IsCancellationRequested)
        {
            if (config.GetValue<bool>("BookingJobs:Enabled", true)
                && !(env.IsDevelopment() && config.GetValue<bool>("Preview:UseSampleCatalogue")))
            {
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    var bookings = scope.ServiceProvider.GetRequiredService<BookingService>();
                    await bookings.ExpireHoldsAsync(stoppingToken);
                    await bookings.CompleteSessionsAsync(stoppingToken);
                    await scope.ServiceProvider.GetRequiredService<BookingMailService>().SendDueAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception ex) { logger.LogWarning("Booking jobs could not finish ({Type}). Check database setup; the next cycle will retry.", ex.GetType().Name); }
            }
            try { if (!await timer.WaitForNextTickAsync(stoppingToken)) break; }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
        }
    }
}
