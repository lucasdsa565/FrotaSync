using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrotaSync.Data.Configurations
{
    public class MotoristaConfiguration : IEntityTypeConfiguration<Motorista>
    {
        /// <summary>Configura a tabela e as propriedades de motoristas.</summary>
        public void Configure(EntityTypeBuilder<Motorista> builder)
        {
            builder.ToTable("Motoristas");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.CNH)
                .IsRequired()
                .HasMaxLength(11);

            builder.HasIndex(m => m.CNH)
                .IsUnique();

            builder.Property(m => m.CategoriaCNH)
                .IsRequired()
                .HasMaxLength(1);

            builder.Property(m => m.ValidadeCNH)
                .IsRequired()
                .HasColumnType("date");
        }
    }
}
