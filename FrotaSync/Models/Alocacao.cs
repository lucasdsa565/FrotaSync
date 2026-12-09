using System.ComponentModel.DataAnnotations;
using FrotaSync.Models.Enums;

namespace FrotaSync.Models
{
    public class Alocacao
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid VeiculoId { get; set; }

        public Veiculo Veiculo { get; set; } = default!;

        [Required]
        public Guid MotoristaId { get; set; }

        public Motorista Motorista { get; set; } = default!;

        [Required]
        public DateTime DataHoraInicio { get; set; }

        public DateTime? DataHoraFim { get; set; }

        public StatusAlocacao StatusAlocacao { get; set; } = StatusAlocacao.ATIVA;
    }
}
