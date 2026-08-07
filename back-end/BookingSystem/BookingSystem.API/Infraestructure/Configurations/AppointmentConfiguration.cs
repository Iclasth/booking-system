using BookingSystem.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingSystem.API.Infrastructure.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartTime)
                .IsRequired();

            builder.Property(x => x.EndTime)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(20); // Ex: "Pending", "Confirmed"

            // Relacionamento com Cliente (ApplicationUser)
            builder.HasOne(x => x.Client)
                .WithMany(u => u.Appointments)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict); // Se apagar o cliente, não apaga o histórico do agendamento à força

            // Relacionamento com Profissional (Provider)
            builder.HasOne(x => x.Provider)
                .WithMany(p => p.Appointments)
                .HasForeignKey(x => x.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Serviço (Service)
            builder.HasOne(x => x.Service)
                .WithMany() // O serviço não precisa necessariamente saber quais agendamentos ele tem
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}