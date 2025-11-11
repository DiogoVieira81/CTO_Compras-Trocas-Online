using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Background
{
    public class AdCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AdCleanupService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromHours(24);

        public AdCleanupService(IServiceProvider serviceProvider, ILogger<AdCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AdCleanupService iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                        var expirationDate = DateTime.UtcNow.AddDays(-7);

                        var adsToDelete = await context.Ads
                            .Where(a => a.Quantity == 0 && !a.Restock && a.OutOfStockAt != null && a.OutOfStockAt <= expirationDate)
                            .ToListAsync(stoppingToken);

                        if (adsToDelete.Any())
                        {
                            _logger.LogInformation($"Encontrados {adsToDelete.Count} anúncios para apagar.");

                            foreach (var ad in adsToDelete)
                            {
                                if (ad.Transactions.Any() || ad.Reports.Any())
                                {
                                    ad.Active = false;
                                    _logger.LogInformation($"Soft delete aplicado ao anúncio ID {ad.AdId}");
                                }
                                else
                                {
                                    context.Ads.Remove(ad);
                                    _logger.LogInformation($"Anúncio ID {ad.AdId} removido permanentemente.");
                                }
                            }

                            await context.SaveChangesAsync(stoppingToken);

                            _logger.LogInformation("Anúncios antigos apagados com sucesso.");
                        }
                        else
                        {
                            _logger.LogInformation("Nenhum anúncio para apagar.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao executar a limpeza de anúncios.");
                }

                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("AdCleanupService parado.");
        }
    }

}