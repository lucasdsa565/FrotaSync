using System.ComponentModel.DataAnnotations;
using FrotaSync.Models.Enums;

namespace FrotaSync.Models
{
    public class Manutencao
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid VeiculoId { get; set; }

        public Veiculo Veiculo { get; set; } = default!;

        [Required]
        [StringLength(255)]
        public string DescricaoServico { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal ValorEstimado { get; set; }

        [Required]
        public DateTime DataSolicitacao { get; set; }

        public StatusManutencao StatusManutencao { get; set; } = StatusManutencao.AGUARDANDO;
    }
}
