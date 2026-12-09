using FrotaSync.Models;
using FrotaSync.Models.Enums;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.VeiculoPages;

[Authorize(Roles = "Gestor de Frota")]
public class IndexModel : PageModel
{
    private readonly VeiculoService _veiculoService;

    /// <summary>Inicializa a página de consulta de veículos.</summary>
    public IndexModel(VeiculoService veiculoService)
    {
        _veiculoService = veiculoService;
    }

    public IList<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
    public int VeiculosEmManutencao { get; private set; }

    // Carrega os veículos e seus indicadores para a listagem principal.
    public async Task OnGetAsync()
    {
        Veiculos = await _veiculoService.ListarTodosAsync();
        VeiculosEmManutencao = Veiculos.Count(v => v.Status == StatusVeiculo.EM_MANUTENCAO);
    }
}

