using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.BackgroundServices
{
    /// <summary>
    /// Stores the missed and the completed bookings every few minutes.
    /// </summary>
    public sealed class FinishedAppointmentBackgroundService : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

        private readonly IServiceScopeFactory _scopeFactory;


        public FinishedAppointmentBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }


        /// <inheritdoc />
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Interval);
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var service = scope.ServiceProvider.GetRequiredService<IServiceManager>();
                    await service.Appointment.UpdateFinishedAsync(stoppingToken);
                }
                catch (Exception) when (!stoppingToken.IsCancellationRequested)
                {
                    // An unhandled exception would stop the whole application; the next round tries again.
                }
            }
        }
    }
}
