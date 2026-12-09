using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.MotoristaPages;

[Authorize(Roles = "Gestor de Frota")]
public class IndexModel : PageModel
{
    private readonly MotoristaService _motoristaService;

    /// <summary>Inicializa a página de consulta de motoristas.</summary>
    public IndexModel(MotoristaService motoristaService)
    {
        _motoristaService = motoristaService;
    }

    public IList<Motorista> Motoristas { get; set; } = new List<Motorista>();

    // Carrega os motoristas para a listagem principal.
    public async Task OnGetAsync()
    {
        Motoristas = await _motoristaService.ListarTodosAsync();
    }
}
