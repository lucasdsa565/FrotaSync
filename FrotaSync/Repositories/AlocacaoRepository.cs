using FrotaSync.Data;
using FrotaSync.Models;
using FrotaSync.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Repositories
{
    public class AlocacaoRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>Inicializa o repositório de alocações.</summary>
        public AlocacaoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>Consulta todas as alocações com seus veículos e motoristas.</summary>
        public async Task<List<Alocacao>> ListarTodosAsync()
        {
            return await _context.Alocacoes
                .Include(a => a.Veiculo)
                .Include(a => a.Motorista)
                .OrderByDescending(a => a.DataHoraInicio)
                .ToListAsync();
        }

        /// <summary>Consulta uma alocação pelo identificador com seus relacionamentos.</summary>
        public async Task<Alocacao?> BuscarPorIdAsync(Guid id)
        {
            return await _context.Alocacoes
                .Include(a => a.Veiculo)
                .Include(a => a.Motorista)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        /// <summary>Consulta uma alocação pelo identificador incluindo o veículo.</summary>
        public async Task<Alocacao?> BuscarComVeiculoPorIdAsync(Guid id)
        {
            return await _context.Alocacoes
                .Include(a => a.Veiculo)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        /// <summary>Verifica se o veículo possui uma alocação ativa.</summary>
        public async Task<bool> PossuiAlocacaoAtivaAsync(Guid veiculoId)
        {
            return await _context.Alocacoes.AnyAsync(a =>
                a.VeiculoId == veiculoId &&
                a.StatusAlocacao == StatusAlocacao.ATIVA);
        }

        /// <summary>Consulta as alocações iniciadas no período informado.</summary>
        public async Task<List<Alocacao>> ListarPorPeriodoAsync(DateTime dataInicial, DateTime dataFinal)
        {
            DateTime inicio = dataInicial.Date;
            DateTime fimExclusivo = dataFinal.Date.AddDays(1);

            return await _context.Alocacoes
                .AsNoTracking()
                .Include(a => a.Veiculo)
                .Include(a => a.Motorista)
                .Where(a => a.DataHoraInicio >= inicio && a.DataHoraInicio < fimExclusivo)
                .OrderByDescending(a => a.DataHoraInicio)
                .ToListAsync();
        }

        /// <summary>Adiciona uma alocação ao contexto para posterior salvamento.</summary>
        public void Adicionar(Alocacao alocacao)
        {
            _context.Alocacoes.Add(alocacao);
        }

        /// <summary>Persiste as alterações de alocações no banco de dados.</summary>
        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
