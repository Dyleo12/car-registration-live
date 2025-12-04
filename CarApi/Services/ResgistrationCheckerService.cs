using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using CarApi.Hubs;

namespace CarApi.Services
{
    public class RegistrationCheckerService : BackgroundService
    {
        private readonly CarRepository _repo;
        private readonly IHubContext<RegistrationHub> _hub;
        private readonly ILogger<RegistrationCheckerService> _logger;

        public RegistrationCheckerService(CarRepository repo, IHubContext<RegistrationHub> hub, ILogger<RegistrationCheckerService> logger)
        {
            _repo = repo;
            _hub = hub;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("RegistrationCheckerService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var statuses = _repo.Cars.Select(car => new
                    {
                        car.Id, //not used but would be relevant for a real situation
                        car.Make,
                        car.Model,
                        RegistrationExpiry = car.RegistrationExpiry,
                        IsExpired = car.RegistrationExpiry < DateTime.UtcNow
                    }).ToList();

                    await _hub.Clients.All.SendAsync("RegistrationStatus", statuses, cancellationToken: stoppingToken);

                    _logger.LogDebug("Pushed registration statuses to clients. Count: {count}", statuses.Count);
                }
                catch (OperationCanceledException) { /* shutting down */ }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in RegistrationCheckerService loop");
                }
            
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }

            _logger.LogInformation("RegistrationCheckerService stopped.");
        }
    }
}
