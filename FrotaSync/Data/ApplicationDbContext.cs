using FrotaSync.Data.Configurations;
using FrotaSync.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        /// <summary>Inicializa o contexto de dados da aplicação.</summary>
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Veiculo> Veiculos { get; set; }

        public DbSet<Motorista> Motoristas { get; set; }

        public DbSet<Alocacao> Alocacoes { get; set; }

        public DbSet<Manutencao> Manutencoes { get; set; }

        /// <summary>Aplica as configurações de entidade do contexto.</summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}