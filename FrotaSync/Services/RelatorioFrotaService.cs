using FrotaSync.Models;
using FrotaSync.Models.Enums;
using FrotaSync.Repositories;

namespace FrotaSync.Services
{
    public class RelatorioFrotaService
    {
        private readonly VeiculoRepository _veiculoRepository;
        private readonly MotoristaRepository _motoristaRepository;
        private readonly AlocacaoRepository _alocacaoRepository;
        private readonly ManutencaoRepository _manutencaoRepository;

        /// <summary>Inicializa o serviço responsável pelas consultas de relatórios.</summary>
        public RelatorioFrotaService(
            VeiculoRepository veiculoRepository,
            MotoristaRepository motoristaRepository,
            AlocacaoRepository alocacaoRepository,
            ManutencaoRepository manutencaoRepository)
        {
            _veiculoRepository = veiculoRepository;
            _motoristaRepository = motoristaRepository;
            _alocacaoRepository = alocacaoRepository;
            _manutencaoRepository = manutencaoRepository;
        }

        /// <summary>Conta os veículos, opcionalmente filtrando pelo status.</summary>
        public async Task<int> ContarVeiculosAsync(StatusVeiculo? status = null)
        {
            return await _veiculoRepository.ContarAsync(status);
        }

        /// <summary>Calcula o percentual de veículos disponíveis na frota.</summary>
        public async Task<decimal> CalcularPercentualDisponibilidadeAsync()
        {
            int totalVeiculos = await ContarVeiculosAsync();
            int veiculosDisponiveis = await ContarVeiculosAsync(StatusVeiculo.DISPONIVEL);

            return totalVeiculos == 0
                ? 0
                : Math.Round((decimal)veiculosDisponiveis / totalVeiculos * 100, 2);
        }

        /// <summary>Lista motoristas com CNH vencida ou próxima do vencimento.</summary>
        public async Task<List<Motorista>> ListarMotoristasComCnhEmAlertaAsync()
        {
            return await _motoristaRepository.ListarComCnhEmAlertaAsync();
        }

        /// <summary>Lista alocações iniciadas dentro do período informado.</summary>
        public async Task<List<Alocacao>> ListarAlocacoesPorPeriodoAsync(DateTime dataInicial, DateTime dataFinal)
        {
            return await _alocacaoRepository.ListarPorPeriodoAsync(dataInicial, dataFinal);
        }

        /// <summary>Lista manutenções solicitadas dentro do período informado.</summary>
        public async Task<List<Manutencao>> ListarManutencoesPorPeriodoAsync(DateTime dataInicial, DateTime dataFinal)
        {
            return await _manutencaoRepository.ListarPorPeriodoAsync(dataInicial, dataFinal);
        }
    }
}
