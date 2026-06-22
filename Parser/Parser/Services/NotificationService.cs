using DataBase;
using Microsoft.EntityFrameworkCore;

namespace Parser.Services
{
    public class NotificationService(IConfiguration config, IServiceProvider serviceProvider) : BackgroundService
    {
        private readonly IConfiguration _config = config;
        private readonly IServiceProvider _serviceProvider = serviceProvider;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var targetTime = now.Date.AddHours(12);

                if (now >= targetTime)
                {
                    targetTime = targetTime.AddDays(1);
                }

                var delay = targetTime - now;
                await Task.Delay(delay, stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var parserDb = scope.ServiceProvider.GetRequiredService<ParserDbContext>();
                    var parsingService = scope.ServiceProvider.GetRequiredService<ParsingService>();
                    await NotifySubscriber(_config, parserDb, parsingService);
                }
            }
        }

        private static async Task NotifySubscriber(IConfiguration config, ParserDbContext parserDb, ParsingService parsingService)
        {
            var flats = await parserDb.Flats.ToListAsync();
            foreach (var flat in flats)
            {
                var currentFlat = await parsingService.Parse(flat.Link);
                if (!currentFlat.Price.Equals(flat.Price))
                {
                    flat.Price = currentFlat.Price;
                    var subscribers = await parserDb.Subscriptions.Where(s => s.FlatId.Equals(flat.Id)).Select(s => s.SubscriberId).ToListAsync();
                    var emails = await parserDb.Subscribers.Where(s => subscribers.Contains(s.Id)).Select(s => s.Email).ToListAsync();
                    foreach (var email in emails)
                    {
                        await EmailNotification(email, $"Изменилась цена на квартиру {flat.Link} : {flat.Price}");
                    }
                }
            }
            
        }

        private static async Task EmailNotification(string email, string message)
        {
            throw new NotImplementedException("Уведомление подписанта о изменении цены");
        }
    }
}
