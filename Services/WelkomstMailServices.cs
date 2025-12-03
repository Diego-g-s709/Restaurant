using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Restaurant.Data.UnitOfWork;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Restaurant.Services
{
    public class WelkomstMailService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<WelkomstMailService> _logger;

        public WelkomstMailService(IServiceScopeFactory scopeFactory, ILogger<WelkomstMailService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

                    var pendingReservations = await unitOfWork.Reservaties
                        .Query()
                        .Where(r => r.WelkomstmailVerstuurdOp == null && r.Datum >= DateTime.Today)
                        .Include(r => r.CustomUser)
                        .Include(r => r.Tijdslot)
                        .ToListAsync();



                    foreach (var reservatie in pendingReservations)
                    {
                        var template = await unitOfWork.Mails.GetTemplateAsync("Welkomstmail");

                        if (string.IsNullOrEmpty(template))
                        {
                            _logger.LogError("Template 'Welkomstmail' niet gevonden.");
                            continue;
                        }

                        string body = template
                            .Replace("{{Naam}}", reservatie.CustomUser?.Voornaam ?? "Gast")
                            .Replace("{{Datum}}", reservatie.Datum?.ToString("dd/MM/yyyy"))
                            .Replace("{{AantalPersonen}}", reservatie.AantalPersonen.ToString())
                            .Replace("{{Tijd}}", reservatie.Tijdslot?.Naam ?? "Onbekend");


                        var result = emailService.SendEmail(reservatie.CustomUser.Email, "Welkom bij Tropica!", body);

                        if (result)
                        {
                            reservatie.WelkomstmailVerstuurdOp = DateTime.Now;
                            _logger.LogInformation($"Mail verzonden naar {reservatie.CustomUser.Email}");
                        }
                        else
                        {
                            _logger.LogWarning($"Mislukt voor {reservatie.CustomUser.Email}, opnieuw proberen later.");
                        }
                    }

                    await unitOfWork.SaveAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Fout in WelkomstMailService");
                }

                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }
    }
}
