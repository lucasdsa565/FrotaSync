using FrotaSync.Models;
using FrotaSync.Models.InputModels;
using FrotaSync.Repositories;

namespace FrotaSync.Services
{
    public class MotoristaService
    {
        private readonly MotoristaRepository _motoristaRepository;

        /// <summary>Inicializa o serviço responsável pelas operações de motoristas.</summary>
        public MotoristaService(MotoristaRepository motoristaRepository)
        {
            _motoristaRepository = motoristaRepository;
        }

        /// <summary>Lista todos os motoristas cadastrados.</summary>
        public async Task<List<Motorista>> ListarTodosAsync()
        {
            return await _motoristaRepository.ListarTodosAsync();
        }

        /// <summary>Busca um motorista pelo identificador.</summary>
        public async Task<Motorista?> BuscarPorIdAsync(Guid id)
        {
            return await _motoristaRepository.BuscarPorIdAsync(id);
        }

        /// <summary>Verifica se a CNH já está cadastrada.</summary>
        public async Task<bool> CnhExisteAsync(string cnh, Guid? ignorarId = null)
        {
            string cnhNormalizada = cnh.Trim().ToUpperInvariant();
            return await _motoristaRepository.CnhExisteAsync(cnhNormalizada, ignorarId);
        }

        /// <summary>Cadastra um motorista após normalizar seus dados.</summary>
        public async Task CadastrarAsync(MotoristaInputModel input)
        {
            var motorista = new Motorista
            {
                Nome = input.Nome.Trim(),
                CNH = input.CNH.Trim().ToUpperInvariant(),
                CategoriaCNH = input.CategoriaCNH.Trim().ToUpperInvariant(),
                ValidadeCNH = input.ValidadeCNH!.Value.Date
            };

            _motoristaRepository.Adicionar(motorista);
            await _motoristaRepository.SalvarAsync();
        }

        /// <summary>Atualiza os dados de um motorista existente.</summary>
        public async Task<bool> AtualizarAsync(Guid id, MotoristaInputModel input)
        {
            var motorista = await BuscarPorIdAsync(id);

            if (motorista == null)
            {
                return false;
            }

            motorista.Nome = input.Nome.Trim();
            motorista.CNH = input.CNH.Trim().ToUpperInvariant();
            motorista.CategoriaCNH = input.CategoriaCNH.Trim().ToUpperInvariant();
            motorista.ValidadeCNH = input.ValidadeCNH!.Value.Date;

            await _motoristaRepository.SalvarAsync();
            return true;
        }

        /// <summary>Exclui um motorista que não possui alocações relacionadas.</summary>
        public async Task<bool> ExcluirAsync(Guid id)
        {
            var motorista = await BuscarPorIdAsync(id);

            if (motorista == null || await _motoristaRepository.PossuiAlocacoesAsync(id))
            {
                return false;
            }

            _motoristaRepository.Remover(motorista);
            await _motoristaRepository.SalvarAsync();
            return true;
        }
    }
}
