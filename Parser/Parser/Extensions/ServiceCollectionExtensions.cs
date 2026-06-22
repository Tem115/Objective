using Parser.Services;

namespace Parser.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddHostedService<NotificationService>();
            services.AddScoped<LoggerService>();
            services.AddScoped<ParsingService>();
            services.AddScoped<SubscriptionService>();
            return services;
        }
    }
}
