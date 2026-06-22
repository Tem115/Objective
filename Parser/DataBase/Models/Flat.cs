namespace DataBase.Models
{
    public class Flat
    {
        public Guid Id { get; set; }

        public required string Link { get; set; }

        public decimal Price { get; set; }

        public required string Description { get; set; }
    }
}
