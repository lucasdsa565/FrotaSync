using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrotaSync.Data.Configurations
{
    public class ManutencaoConfiguration : IEntityTypeConfiguration<Manutencao>
    {
        /// <summary>Configura a tabela, propriedades e relacionamento de manutenções.</summary>
        public void Configure(EntityTypeBuilder<Manutencao> builder)
        {
            builder.ToTable("Manutencoes");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.DescricaoServico)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(m => m.ValorEstimado)
                .HasPrecision(12, 2)
                .IsRequired();

            builder.Property(m => m.DataSolicitacao)
                .IsRequired();

            builder.Property(m => m.StatusManutencao)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(13);

            builder.HasOne(m => m.Veiculo)
                .WithMany()
                .HasForeignKey(m => m.VeiculoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
