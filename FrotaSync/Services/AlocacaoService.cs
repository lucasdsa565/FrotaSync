using FrotaSync.Models;
using FrotaSync.Models.Enums;
using FrotaSync.Models.InputModels;
using FrotaSync.Repositories;

namespace FrotaSync.Services
{
    public class AlocacaoService
    {
        private readonly VeiculoRepository _veiculoRepository;
        private readonly MotoristaRepository _motoristaRepository;
        private readonly AlocacaoRepository _alocacaoRepository;

        /// Inicializa o serviço responsável pelas regras de alocação.
        public AlocacaoService(
            VeiculoRepository veiculoRepository,
            MotoristaRepository motoristaRepository,
            AlocacaoRepository alocacaoRepository)
        {
            _veiculoRepository = veiculoRepository;
            _motoristaRepository = motoristaRepository;
            _alocacaoRepository = alocacaoRepository;
        }

        /// Lista todas as alocações cadastradas.
        public async Task<List<Alocacao>> ListarTodosAsync()
        {
            return await _alocacaoRepository.ListarTodosAsync();
        }

        /// Busca uma alocação pelo identificador.
        public async Task<Alocacao?> BuscarPorIdAsync(Guid id)
        {
            return await _alocacaoRepository.BuscarPorIdAsync(id);
        }

        /// Valida e cria uma nova alocação, atualizando o status do veículo.
        public async Task<(bool Sucesso, string? Erro)> CriarAsync(AlocacaoInputModel input)
        {
            if (input.VeiculoId == null || input.MotoristaId == null)
            {
                return (false, "Selecione o veículo e o motorista.");
            }

            var veiculo = await _veiculoRepository.BuscarPorIdAsync(input.VeiculoId.Value);
            var motorista = await _motoristaRepository.BuscarPorIdAsync(input.MotoristaId.Value);

            if (veiculo == null || motorista == null)
            {
                return (false, "Veículo ou motorista não encontrado.");
            }

            if (veiculo.Status != StatusVeiculo.DISPONIVEL)
            {
                return (false, "O veículo precisa estar disponível para ser alocado.");
            }

            if (motorista.ValidadeCNH.Date < DateTime.Today)
            {
                return (false, "O motorista possui CNH vencida.");
            }

            if (!CategoriaCompativel(motorista.CategoriaCNH, veiculo.CategoriaExigida))
            {
                return (false, "A categoria da CNH não é compatível com a categoria exigida pelo veículo.");
            }

            if (await _alocacaoRepository.PossuiAlocacaoAtivaAsync(veiculo.Id))
            {
                return (false, "O veículo já possui uma alocação ativa.");
            }

            var alocacao = new Alocacao
            {
                VeiculoId = veiculo.Id,
                MotoristaId = motorista.Id,
                DataHoraInicio = DateTime.Now,
                StatusAlocacao = StatusAlocacao.ATIVA
            };

            veiculo.Status = StatusVeiculo.EM_USO;
            _alocacaoRepository.Adicionar(alocacao);
            await _alocacaoRepository.SalvarAsync();

            return (true, null);
        }

        /// Conclui uma alocação e registra a quilometragem final do veículo.
        public async Task<(bool Sucesso, string? Erro)> DevolverAsync(Guid id, int quilometragemFinal)
        {
            var alocacao = await _alocacaoRepository.BuscarComVeiculoPorIdAsync(id);

            if (alocacao == null)
            {
                return (false, "Alocação não encontrada.");
            }

            if (alocacao.StatusAlocacao != StatusAlocacao.ATIVA)
            {
                return (false, "Somente alocações ativas podem ser devolvidas.");
            }

            if (quilometragemFinal < alocacao.Veiculo.Quilometragem)
            {
                return (false, "A quilometragem final não pode ser inferior à quilometragem atual do veículo.");
            }

            alocacao.Veiculo.Quilometragem = quilometragemFinal;
            alocacao.Veiculo.Status = StatusVeiculo.DISPONIVEL;
            alocacao.StatusAlocacao = StatusAlocacao.CONCLUIDA;
            alocacao.DataHoraFim = DateTime.Now;

            await _alocacaoRepository.SalvarAsync();
            return (true, null);
        }

        /// Verifica se a categoria da CNH atende à categoria exigida.
        public static bool CategoriaCompativel(string categoriaMotorista, string categoriaExigida)
        {
            string categoriaMotoristaNormalizada = categoriaMotorista.Trim().ToUpperInvariant();
            string categoriaExigidaNormalizada = categoriaExigida.Trim().ToUpperInvariant();

            return categoriaMotoristaNormalizada switch
            {
                "AB" => categoriaExigidaNormalizada is "A" or "B",
                "A" => categoriaExigidaNormalizada == "A",
                "B" => categoriaExigidaNormalizada == "B",
                "C" => categoriaExigidaNormalizada == "C",
                "D" => categoriaExigidaNormalizada == "D",
                "E" => categoriaExigidaNormalizada == "E",
                _ => false
            };
        }
    }
}
