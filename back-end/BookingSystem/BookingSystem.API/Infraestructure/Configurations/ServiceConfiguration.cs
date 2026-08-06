using BookingSystem.API.Entities; // Ajuste para o namespace correto
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingSystem.API.Infrastructure.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            // Define o nome da tabela (opcional, o EF já pluraliza, mas é bom ser explícito)
            builder.ToTable("Services");

            // Chave Primária
            builder.HasKey(x => x.Id);

            // Propriedades
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100); // Impede que o banco crie um nvarchar(max) pesadíssimo

            builder.Property(x => x.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Regra de ouro para dinheiro: sempre defina a precisão!

            // Relacionamento: Um serviço tem 1 Profissional, e o Profissional tem N serviços
            builder.HasOne(x => x.Provider)
                .WithMany(p => p.Services)
                .HasForeignKey(x => x.ProviderId)
                .OnDelete(DeleteBehavior.Restrict); // Evita deletar um prestador e apagar os serviços em cascata sem querer
        }
    }
}