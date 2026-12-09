using FrotaSync.Data;
using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Repositories
{
    public class ManutencaoRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>Inicializa o repositório de manutenções.</summary>
        public ManutencaoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>Consulta todas as manutenções com seus veículos.</summary>
        public async Task<List<Manutencao>> ListarTodosAsync()
        {
            return await _context.Manutencoes
                .Include(m => m.Veiculo)
                .OrderByDescending(m => m.DataSolicitacao)
                .ToListAsync();
        }

        /// <summary>Consulta uma manutenção pelo identificador.</summary>
        public async Task<Manutencao?> BuscarPorIdAsync(Guid id)
        {
            return await _context.Manutencoes
                .Include(m => m.Veiculo)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <summary>Consulta as manutenções solicitadas no período informado.</summary>
        public async Task<List<Manutencao>> ListarPorPeriodoAsync(DateTime dataInicial, DateTime dataFinal)
        {
            DateTime inicio = dataInicial.Date;
            DateTime fimExclusivo = dataFinal.Date.AddDays(1);

            return await _context.Manutencoes
                .AsNoTracking()
                .Include(m => m.Veiculo)
                .Where(m => m.DataSolicitacao >= inicio && m.DataSolicitacao < fimExclusivo)
                .OrderByDescending(m => m.DataSolicitacao)
                .ToListAsync();
        }

        /// <summary>Adiciona uma manutenção ao contexto para posterior salvamento.</summary>
        public void Adicionar(Manutencao manutencao)
        {
            _context.Manutencoes.Add(manutencao);
        }

        /// <summary>Persiste as alterações de manutenções no banco de dados.</summary>
        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
