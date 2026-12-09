using System.ComponentModel.DataAnnotations;

namespace FrotaSync.Models.InputModels
{
    public class AlocacaoInputModel
    {
        [Required(ErrorMessage = "Selecione um veículo.")]
        public Guid? VeiculoId { get; set; }

        [Required(ErrorMessage = "Selecione um motorista.")]
        public Guid? MotoristaId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quilometragem final não pode ser negativa.")]
        public int? QuilometragemFinal { get; set; }
    }
}
