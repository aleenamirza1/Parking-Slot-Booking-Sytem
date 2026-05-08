using System.Threading.Tasks;
using System.Threading;
using System;
using CrudApp.Interfaces;

namespace CrudApp.Services
{
    public class BookingExpiryService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BookingExpiryService> _logger;

        public BookingExpiryService(IServiceProvider serviceProvider, ILogger<BookingExpiryService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var bookingService = scope.ServiceProvider.GetRequiredService<IBooking>();

                    await bookingService.CheckAndUpdateExpiredBookingsAsync();
                    _logger.LogInformation("Checked for expired bookings at {Time}", DateTime.Now);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error checking expired bookings");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}