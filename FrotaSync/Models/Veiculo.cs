using FrotaSync.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FrotaSync.Models
{
    public class Veiculo
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "A placa é obrigatória.")]
        [StringLength(8, ErrorMessage = "A placa deve ter no máximo 8 caracteres.")]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "O modelo é obrigatório.")]
        [StringLength(50, ErrorMessage = "O modelo deve ter no máximo 50 caracteres.")]
        public string Modelo { get; set; } = string.Empty;

        [Range(1901, 2100, ErrorMessage = "Informe um ano válido.")]
        public int Ano { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quilometragem não pode ser negativa.")]
        public int Quilometragem { get; set; }

        [Required(ErrorMessage = "A categoria exigida é obrigatória.")]
        [RegularExpression("^[ABCDE]$", ErrorMessage = "Informe uma categoria válida: A, B, C, D ou E.")]
        public string CategoriaExigida { get; set; } = string.Empty;

        public StatusVeiculo Status { get; set; } = StatusVeiculo.DISPONIVEL;
    }
}
