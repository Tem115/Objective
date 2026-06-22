using DataBase;
using DataBase.Models;
using Microsoft.EntityFrameworkCore;

namespace Parser.Services
{
    public class SubscriptionService(ParserDbContext parserDb, ParsingService parsingService, LoggerService loggerService)
    {
        private readonly ParserDbContext _parserDb = parserDb;
        private readonly ParsingService _parsingService = parsingService;
        private readonly LoggerService _loggerService = loggerService;

        public async Task Registration(string adLink, string email)
        {
            _loggerService.Info("Registration: Start");
            using (var transaction = await _parserDb.Database.BeginTransactionAsync())
            {
                _loggerService.Info("Registration: Start Transaction");
                _loggerService.Info("Registration: Subscriber Search");
                Subscriber? subscriber = _parserDb.Subscribers.FirstOrDefault(s => s.Email.Equals(email));
                if (subscriber is null)
                {
                    subscriber = new Subscriber() { Email = email };
                    await _parserDb.Subscribers.AddAsync(subscriber);
                    await _parserDb.SaveChangesAsync();
                }
                _loggerService.Info("Registration: Subscriber Found");

                _loggerService.Info("Registration: Flat Search");
                Flat? flat = _parserDb.Flats.FirstOrDefault(f => f.Link.Equals(adLink));
                if (flat is null)
                {
                    flat = await _parsingService.Parse(adLink);
                    await _parserDb.Flats.AddAsync(flat);
                    await _parserDb.SaveChangesAsync();
                }
                _loggerService.Info("Registration: Flat Found");

                _loggerService.Info("Registration: Subscription Search");
                Subscription? subscription = _parserDb.Subscriptions.FirstOrDefault(s => s.FlatId.Equals(flat.Id) && s.SubscriberId.Equals(subscriber.Id));
                if (subscription is null)
                {
                    subscription = new Subscription() { FlatId = flat.Id, SubscriberId = subscriber.Id };
                    await _parserDb.Subscriptions.AddAsync(subscription);
                    await _parserDb.SaveChangesAsync();
                }
                _loggerService.Info("Registration: Subscription Found");

                await transaction.CommitAsync();
                _loggerService.Info("Registration: End Transaction");
            }
        }

        public async Task<IEnumerable<Flat>> GetCurrentData(string email)
        {
            Subscriber? subscriber = await _parserDb.Subscribers.FirstOrDefaultAsync(s => s.Email.Equals(email));
            if (subscriber is not null)
            {
                var subscriptionsID = _parserDb.Subscriptions.Where(s => s.SubscriberId.Equals(subscriber.Id)).Select(s => s.FlatId).ToList();
                return await _parserDb.Flats.Where(f => subscriptionsID.Contains(f.Id)).ToListAsync();
            }
            else
            { 
                return Enumerable.Empty<Flat>();
            }
        }

    }
}
