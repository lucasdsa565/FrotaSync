using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.MotoristaPages;

[Authorize(Roles = "Gestor de Frota")]
public class DetailsModel : PageModel
{
    private readonly MotoristaService _motoristaService;

    /// <summary>Inicializa a página de detalhes de motoristas.</summary>
    public DetailsModel(MotoristaService motoristaService)
    {
        _motoristaService = motoristaService;
    }

    public Motorista Motorista { get; set; } = default!;

    // Carrega os dados do motorista selecionado para visualização.
    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var motorista = await _motoristaService.BuscarPorIdAsync(id.Value);

        if (motorista == null)
        {
            return NotFound();
        }

        Motorista = motorista;
        return Page();
    }
}
