using FrotaSync.Data;
using FrotaSync.Models;
using FrotaSync.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Repositories
{
    public class VeiculoRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>Inicializa o repositório de veículos.</summary>
        public VeiculoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>Consulta todos os veículos ordenados pela placa.</summary>
        public async Task<List<Veiculo>> ListarTodosAsync()
        {
            return await _context.Veiculos
                .OrderBy(v => v.Placa)
                .ToListAsync();
        }

        /// <summary>Consulta um veículo pelo identificador.</summary>
        public async Task<Veiculo?> BuscarPorIdAsync(Guid id)
        {
            return await _context.Veiculos
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        /// <summary>Verifica se uma placa já existe, desconsiderando um registro opcional.</summary>
        public async Task<bool> PlacaExisteAsync(string placa, Guid? ignorarId = null)
        {
            return await _context.Veiculos.AnyAsync(v =>
                v.Placa == placa &&
                (ignorarId == null || v.Id != ignorarId));
        }

        /// <summary>Conta os veículos, opcionalmente filtrando pelo status.</summary>
        public async Task<int> ContarAsync(StatusVeiculo? status = null)
        {
            var consulta = _context.Veiculos.AsNoTracking();

            if (status.HasValue)
            {
                consulta = consulta.Where(v => v.Status == status.Value);
            }

            return await consulta.CountAsync();
        }

        /// <summary>Adiciona um veículo ao contexto para posterior salvamento.</summary>
        public void Adicionar(Veiculo veiculo)
        {
            _context.Veiculos.Add(veiculo);
        }

        /// <summary>Marca um veículo para remoção no contexto.</summary>
        public void Remover(Veiculo veiculo)
        {
            _context.Veiculos.Remove(veiculo);
        }

        /// <summary>Persiste as alterações de veículos no banco de dados.</summary>
        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
