using DataBase.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DataBase
{
    public class ParserDbContext: DbContext
    {
        public ParserDbContext(DbContextOptions<ParserDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Flat> Flats {  get; set; }

        public DbSet<Subscriber> Subscribers { get; set; }

        public DbSet<Subscription> Subscriptions { get; set; }
    }
}
