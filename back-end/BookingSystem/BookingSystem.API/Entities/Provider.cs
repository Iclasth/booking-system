namespace BookingSystem.API.Entities
{
    public class Provider
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
        
        //Relacionamento com o Cliente
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = new();

        //Contem serviços
        public ICollection<Service> Services { get; set; } 
        
        //Contem agendas
        public ICollection<Appointment> Appointments { get; set; }
    }
}
