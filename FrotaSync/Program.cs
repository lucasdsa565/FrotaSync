using FrotaSync.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FrotaSync.Services;
using FrotaSync.Repositories;

namespace FrotaSync
{
    public class Program
    {
        /// <summary>Configura os serviços, o pipeline e inicia a aplicação.</summary>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuração do banco de dados
            var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Configuração do Identity
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

            // Configuração das Razor Pages
            builder.Services.AddRazorPages();

            builder.Services.AddScoped<VeiculoRepository>();
            builder.Services.AddScoped<MotoristaRepository>();
            builder.Services.AddScoped<AlocacaoRepository>();
            builder.Services.AddScoped<ManutencaoRepository>();
            builder.Services.AddScoped<VeiculoService>();
            builder.Services.AddScoped<MotoristaService>();
            builder.Services.AddScoped<AlocacaoService>();
            builder.Services.AddScoped<ManutencaoService>();
            builder.Services.AddScoped<RelatorioFrotaService>();
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                foreach (var role in new[] { "Gestor de Frota", "Operador/Mecânico" })
                {
                    if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                    {
                        roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
                    }
                }
            }

            // Pipeline de requisições HTTP
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}