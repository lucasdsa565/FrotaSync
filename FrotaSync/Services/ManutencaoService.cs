using FrotaSync.Models;
using FrotaSync.Models.Enums;
using FrotaSync.Models.InputModels;
using FrotaSync.Repositories;

namespace FrotaSync.Services
{
    public class ManutencaoService
    {
        private readonly VeiculoRepository _veiculoRepository;
        private readonly ManutencaoRepository _manutencaoRepository;

        /// <summary>Inicializa o serviço responsável pelas regras de manutenção.</summary>
        public ManutencaoService(
            VeiculoRepository veiculoRepository,
            ManutencaoRepository manutencaoRepository)
        {
            _veiculoRepository = veiculoRepository;
            _manutencaoRepository = manutencaoRepository;
        }

        /// <summary>Lista todas as manutenções cadastradas.</summary>
        public async Task<List<Manutencao>> ListarTodosAsync()
        {
            return await _manutencaoRepository.ListarTodosAsync();
        }

        /// <summary>Busca uma manutenção pelo identificador.</summary>
        public async Task<Manutencao?> BuscarPorIdAsync(Guid id)
        {
            return await _manutencaoRepository.BuscarPorIdAsync(id);
        }

        /// <summary>Valida e solicita uma manutenção para um veículo.</summary>
        public async Task<(bool Sucesso, string? Erro)> SolicitarAsync(ManutencaoInputModel input)
        {
            if (input.VeiculoId == null)
            {
                return (false, "Selecione um veículo.");
            }

            var veiculo = await _veiculoRepository.BuscarPorIdAsync(input.VeiculoId.Value);

            if (veiculo == null)
            {
                return (false, "Veículo não encontrado.");
            }

            if (veiculo.Status == StatusVeiculo.EM_USO)
            {
                return (false, "Não é possível solicitar manutenção para um veículo em uso.");
            }

            if (veiculo.Status == StatusVeiculo.EM_MANUTENCAO)
            {
                return (false, "O veículo já está em manutenção.");
            }

            var manutencao = new Manutencao
            {
                VeiculoId = veiculo.Id,
                DescricaoServico = input.DescricaoServico.Trim(),
                ValorEstimado = input.ValorEstimado,
                DataSolicitacao = DateTime.Now,
                StatusManutencao = StatusManutencao.AGUARDANDO
            };

            veiculo.Status = StatusVeiculo.EM_MANUTENCAO;
            _manutencaoRepository.Adicionar(manutencao);
            await _manutencaoRepository.SalvarAsync();

            return (true, null);
        }

        /// <summary>Inicia uma manutenção que estava aguardando atendimento.</summary>
        public async Task<(bool Sucesso, string? Erro)> IniciarAsync(Guid id)
        {
            var manutencao = await BuscarPorIdAsync(id);

            if (manutencao == null)
            {
                return (false, "Manutenção não encontrada.");
            }

            if (manutencao.StatusManutencao != StatusManutencao.AGUARDANDO)
            {
                return (false, "Somente manutenções aguardando podem ser iniciadas.");
            }

            manutencao.StatusManutencao = StatusManutencao.EM_ANDAMENTO;
            await _manutencaoRepository.SalvarAsync();
            return (true, null);
        }

        /// <summary>Conclui uma manutenção e libera o veículo para uso.</summary>
        public async Task<(bool Sucesso, string? Erro)> ConcluirAsync(Guid id)
        {
            var manutencao = await BuscarPorIdAsync(id);

            if (manutencao == null)
            {
                return (false, "Manutenção não encontrada.");
            }

            if (manutencao.StatusManutencao != StatusManutencao.EM_ANDAMENTO)
            {
                return (false, "Somente manutenções em andamento podem ser concluídas.");
            }

            manutencao.StatusManutencao = StatusManutencao.CONCLUIDA;
            manutencao.Veiculo.Status = StatusVeiculo.DISPONIVEL;
            await _manutencaoRepository.SalvarAsync();

            return (true, null);
        }
    }
}
