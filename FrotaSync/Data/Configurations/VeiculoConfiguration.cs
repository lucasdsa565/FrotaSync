using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrotaSync.Data.Configurations
{
    public class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
    {
        /// <summary>Configura a tabela e as propriedades de veículos.</summary>
        public void Configure(EntityTypeBuilder<Veiculo> builder)
        {
            builder.ToTable("Veiculos");

            builder.HasKey(v => v.Id);

            builder.Property(v => v.Placa)
                .IsRequired()
                .HasMaxLength(8);

            builder.HasIndex(v => v.Placa)
                .IsUnique();

            builder.Property(v => v.Modelo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(v => v.Quilometragem)
                .IsRequired();

            builder.Property(v => v.CategoriaExigida)
                .IsRequired()
                .HasMaxLength(1);

            builder.Property(v => v.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(15);
        }
    }
}