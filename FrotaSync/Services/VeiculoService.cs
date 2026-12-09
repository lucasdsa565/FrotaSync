using FrotaSync.Models;
using FrotaSync.Models.Enums;
using FrotaSync.Models.InputModels;
using FrotaSync.Repositories;

namespace FrotaSync.Services
{
    public class VeiculoService
    {
        private readonly VeiculoRepository _veiculoRepository;

        /// <summary>Inicializa o serviço responsável pelas operações de veículos.</summary>
        public VeiculoService(VeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        /// <summary>Lista todos os veículos cadastrados.</summary>
        public async Task<List<Veiculo>> ListarTodosAsync()
        {
            return await _veiculoRepository.ListarTodosAsync();
        }

        /// <summary>Busca um veículo pelo identificador.</summary>
        public async Task<Veiculo?> BuscarPorIdAsync(Guid id)
        {
            return await _veiculoRepository.BuscarPorIdAsync(id);
        }

        /// <summary>Verifica se a placa já está cadastrada.</summary>
        public async Task<bool> PlacaExisteAsync(string placa, Guid? ignorarId = null)
        {
            string placaNormalizada = placa.Trim().ToUpperInvariant();
            return await _veiculoRepository.PlacaExisteAsync(placaNormalizada, ignorarId);
        }

        /// <summary>Cadastra um veículo com os dados normalizados.</summary>
        public async Task CadastrarAsync(VeiculoInputModel input)
        {
            var veiculo = new Veiculo
            {
                Placa = input.Placa.Trim().ToUpperInvariant(),
                Modelo = input.Modelo.Trim(),
                Ano = input.Ano,
                Quilometragem = input.Quilometragem,
                CategoriaExigida = input.CategoriaExigida.Trim().ToUpperInvariant(),
                Status = StatusVeiculo.DISPONIVEL
            };

            _veiculoRepository.Adicionar(veiculo);
            await _veiculoRepository.SalvarAsync();
        }

        /// <summary>Atualiza os dados de um veículo existente.</summary>
        public async Task<bool> AtualizarAsync(Guid id, VeiculoInputModel input)
        {
            var veiculo = await BuscarPorIdAsync(id);

            if (veiculo == null)
            {
                return false;
            }

            veiculo.Placa = input.Placa.Trim().ToUpperInvariant();
            veiculo.Modelo = input.Modelo.Trim();
            veiculo.Ano = input.Ano;
            veiculo.Quilometragem = input.Quilometragem;
            veiculo.CategoriaExigida = input.CategoriaExigida.Trim().ToUpperInvariant();

            await _veiculoRepository.SalvarAsync();
            return true;
        }

        /// <summary>Exclui um veículo somente quando ele está disponível.</summary>
        public async Task<bool> ExcluirAsync(Guid id)
        {
            var veiculo = await BuscarPorIdAsync(id);

            if (veiculo == null || veiculo.Status != StatusVeiculo.DISPONIVEL)
            {
                return false;
            }

            _veiculoRepository.Remover(veiculo);
            await _veiculoRepository.SalvarAsync();
            return true;
        }
    }
}