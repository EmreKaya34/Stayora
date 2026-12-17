using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationStatusWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ReservationStatusWorker> _logger;

        public ReservationStatusWorker(IServiceScopeFactory scopeFactory, ILogger<ReservationStatusWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
            do
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var count = await scope.ServiceProvider.GetRequiredService<IReservationService>().CloseExpiredReservationsAsync();
                    if (count > 0) _logger.LogInformation("Tarihi geçen {Count} rezervasyonun durumu güncellendi.", count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Tarihi geçen rezervasyonlar güncellenemedi.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
