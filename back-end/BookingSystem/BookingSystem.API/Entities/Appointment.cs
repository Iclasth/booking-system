using BookingSystem.API.Entities.Enums;

namespace BookingSystem.API.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Status Status { get; set; }

        //Relacionamento com o Cliente
        public string ClientId { get; set; } = string.Empty;
        public ApplicationUser Client { get; set; } = new();

        //Relacionamento com o Profissional
        public Guid ProviderId { get; set; }
        public Provider Provider { get; set; } = new();

        //Relacionamento com o Serviço prestado
        public Guid ServiceId { get; set; }
        public Service Service { get; set; } = new();
    }
}
