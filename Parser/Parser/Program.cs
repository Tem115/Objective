using DataBase;
using Microsoft.EntityFrameworkCore;
using NLog.Extensions.Logging;
using Parser.Extensions;
using Parser.Services;

namespace Parser
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddNLog();

            builder.Services.AddServices();

            SQLitePCL.Batteries.Init();
            builder.Services.AddDbContext<ParserDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Connection")));

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.UseMiddlewares();

            app.MapPost("/subscription", async (string adLink, string email, SubscriptionService subscriptionService) => await subscriptionService.Registration(adLink, email));

            app.MapGet("/currentFlatsPrices", async (string email, SubscriptionService subscriptionService) => await subscriptionService.GetCurrentData(email));

            app.MapGet("/healthcheck", () => Results.Text("Всё ОК"));

            app.Run();
        }
    }
}
