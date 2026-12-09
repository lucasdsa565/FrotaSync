using System.ComponentModel.DataAnnotations;

namespace FrotaSync.Models.InputModels
{
    public class ManutencaoInputModel
    {
        [Required(ErrorMessage = "Selecione um veículo.")]
        public Guid? VeiculoId { get; set; }

        [Required(ErrorMessage = "A descrição do serviço é obrigatória.")]
        [StringLength(255, ErrorMessage = "A descrição deve ter no máximo 255 caracteres.")]
        public string DescricaoServico { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "O valor estimado não pode ser negativo.")]
        public decimal ValorEstimado { get; set; }
    }
}
