using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.VeiculoPages;

[Authorize(Roles = "Gestor de Frota")]
public class DetailsModel : PageModel
{
    private readonly VeiculoService _veiculoService;

    /// <summary>Inicializa a página de detalhes de veículos.</summary>
    public DetailsModel(VeiculoService veiculoService)
    {
        _veiculoService = veiculoService;
    }

    public Veiculo Veiculo { get; set; } = default!;

    // Carrega os dados do veículo selecionado para visualização.
    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var veiculo = await _veiculoService.BuscarPorIdAsync(id.Value);

        if (veiculo is null)
        {
            return NotFound();
        }

        Veiculo = veiculo;

        return Page();
    }
}