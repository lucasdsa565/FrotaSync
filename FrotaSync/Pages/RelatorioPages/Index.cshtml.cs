using FrotaSync.Models;
using FrotaSync.Services;
using FrotaSync.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.RelatorioPages;

[Authorize(Roles = "Gestor de Frota,Operador/Mecânico")]
public class IndexModel : PageModel
{
    private readonly RelatorioFrotaService _relatorioService;

    /// <summary>Inicializa a página de relatórios da frota.</summary>
    public IndexModel(RelatorioFrotaService relatorioService)
    {
        _relatorioService = relatorioService;
    }

    public int TotalVeiculos { get; set; }
    public int VeiculosDisponiveis { get; set; }
    public int VeiculosEmUso { get; set; }
    public int VeiculosEmManutencao { get; set; }
    public decimal PercentualDisponibilidade { get; set; }
    public IList<Motorista> MotoristasComCnhEmAlerta { get; set; } = new List<Motorista>();
    public IList<Alocacao> AlocacoesNoPeriodo { get; set; } = new List<Alocacao>();
    public IList<Manutencao> ManutencoesNoPeriodo { get; set; } = new List<Manutencao>();

    [BindProperty(SupportsGet = true)]
    public DateTime? DataInicial { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? DataFinal { get; set; }
    public string DataMaximaInicial => DateTime.Today.ToString("yyyy-MM-dd");

    // Carrega os indicadores e aplica os filtros de período informados pelo usuário.
    public async Task<IActionResult> OnGetAsync()
    {
        if (DataInicial.HasValue && DataInicial.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(DataInicial), "A data inicial não pode ser posterior à data de hoje.");
        }

        if (DataInicial.HasValue != DataFinal.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Informe a data inicial e a data final para filtrar o período.");
        }

        if (DataInicial.HasValue && DataFinal.HasValue && DataInicial.Value.Date > DataFinal.Value.Date)
        {
            ModelState.AddModelError(string.Empty, "A data inicial não pode ser posterior à data final.");
        }

        TotalVeiculos = await _relatorioService.ContarVeiculosAsync();
        VeiculosDisponiveis = await _relatorioService.ContarVeiculosAsync(StatusVeiculo.DISPONIVEL);
        VeiculosEmUso = await _relatorioService.ContarVeiculosAsync(StatusVeiculo.EM_USO);
        VeiculosEmManutencao = await _relatorioService.ContarVeiculosAsync(StatusVeiculo.EM_MANUTENCAO);
        PercentualDisponibilidade = await _relatorioService.CalcularPercentualDisponibilidadeAsync();
        MotoristasComCnhEmAlerta = await _relatorioService.ListarMotoristasComCnhEmAlertaAsync();
        if (ModelState.IsValid && DataInicial.HasValue && DataFinal.HasValue)
        {
            AlocacoesNoPeriodo = await _relatorioService.ListarAlocacoesPorPeriodoAsync(DataInicial.Value, DataFinal.Value);
            ManutencoesNoPeriodo = await _relatorioService.ListarManutencoesPorPeriodoAsync(DataInicial.Value, DataFinal.Value);
        }

        return Page();
    }
}
