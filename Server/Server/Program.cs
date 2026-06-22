
namespace Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var app = builder.Build();
            app.UseHttpsRedirection();

            app.MapGet("/count", () => Class.GetCount());

            app.MapPost("/count", (int newCount) => Class.AddToCount(newCount));

            app.Run();
        }
    }
}
