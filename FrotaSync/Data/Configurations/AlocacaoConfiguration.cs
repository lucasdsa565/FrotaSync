using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrotaSync.Data.Configurations
{
    public class AlocacaoConfiguration : IEntityTypeConfiguration<Alocacao>
    {
        /// <summary>Configura a tabela, propriedades e relacionamentos de alocações.</summary>
        public void Configure(EntityTypeBuilder<Alocacao> builder)
        {
            builder.ToTable("Alocacoes");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.DataHoraInicio)
                .IsRequired();

            builder.Property(a => a.StatusAlocacao)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(10);

            builder.HasOne(a => a.Veiculo)
                .WithMany()
                .HasForeignKey(a => a.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Motorista)
                .WithMany()
                .HasForeignKey(a => a.MotoristaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.VeiculoId, a.StatusAlocacao });
        }
    }
}
