using System.ComponentModel.DataAnnotations;

namespace FrotaSync.Models.InputModels
{
    public class MotoristaInputModel
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A CNH é obrigatória.")]
        [StringLength(11, ErrorMessage = "A CNH deve ter no máximo 11 caracteres.")]
        public string CNH { get; set; } = string.Empty;

        [Required(ErrorMessage = "A categoria da CNH é obrigatória.")]
        [RegularExpression("^(A|B|AB|C|D|E)$", ErrorMessage = "Informe uma categoria válida: A, B, AB, C, D ou E.")]
        public string CategoriaCNH { get; set; } = string.Empty;

        [Required(ErrorMessage = "A validade da CNH é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime? ValidadeCNH { get; set; }
    }
}
