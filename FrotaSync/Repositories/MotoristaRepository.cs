using FrotaSync.Data;
using FrotaSync.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Repositories
{
    public class MotoristaRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>Inicializa o repositório de motoristas.</summary>
        public MotoristaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>Consulta todos os motoristas ordenados pelo nome.</summary>
        public async Task<List<Motorista>> ListarTodosAsync()
        {
            return await _context.Motoristas
                .OrderBy(m => m.Nome)
                .ToListAsync();
        }

        /// <summary>Consulta um motorista pelo identificador.</summary>
        public async Task<Motorista?> BuscarPorIdAsync(Guid id)
        {
            return await _context.Motoristas
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <summary>Verifica se uma CNH já existe, desconsiderando um registro opcional.</summary>
        public async Task<bool> CnhExisteAsync(string cnh, Guid? ignorarId = null)
        {
            return await _context.Motoristas.AnyAsync(m =>
                m.CNH == cnh &&
                (ignorarId == null || m.Id != ignorarId));
        }

        /// <summary>Verifica se o motorista possui alocações relacionadas.</summary>
        public async Task<bool> PossuiAlocacoesAsync(Guid id)
        {
            return await _context.Alocacoes.AnyAsync(a => a.MotoristaId == id);
        }

        /// <summary>Consulta motoristas com CNH vencida ou próxima do vencimento.</summary>
        public async Task<List<Motorista>> ListarComCnhEmAlertaAsync()
        {
            DateTime limiteCnh = DateTime.Today.AddDays(30);

            return await _context.Motoristas
                .AsNoTracking()
                .Where(m => m.ValidadeCNH <= limiteCnh)
                .OrderBy(m => m.ValidadeCNH)
                .ToListAsync();
        }

        /// <summary>Adiciona um motorista ao contexto para posterior salvamento.</summary>
        public void Adicionar(Motorista motorista)
        {
            _context.Motoristas.Add(motorista);
        }

        /// <summary>Marca um motorista para remoção no contexto.</summary>
        public void Remover(Motorista motorista)
        {
            _context.Motoristas.Remove(motorista);
        }

        /// <summary>Persiste as alterações de motoristas no banco de dados.</summary>
        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
