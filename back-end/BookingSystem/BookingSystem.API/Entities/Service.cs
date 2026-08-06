namespace BookingSystem.API.Entities
{
    public class Service
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeSpan Duration { get; set; }
        public decimal Price { get; set; }

        //Relacionamento com o Profissional
        public Guid ProviderId { get; set; }
        public Provider Provider { get; set; } = new();
    }
}
