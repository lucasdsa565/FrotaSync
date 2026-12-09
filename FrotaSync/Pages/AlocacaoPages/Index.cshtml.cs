using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.AlocacaoPages;

[Authorize(Roles = "Gestor de Frota")]
public class IndexModel : PageModel
{
    private readonly AlocacaoService _alocacaoService;

    /// <summary>Inicializa a página de consulta de alocações.</summary>
    public IndexModel(AlocacaoService alocacaoService)
    {
        _alocacaoService = alocacaoService;
    }

    public IList<Alocacao> Alocacoes { get; set; } = new List<Alocacao>();

    // Carrega a lista de alocações para consulta do usuário.
    public async Task OnGetAsync()
    {
        Alocacoes = await _alocacaoService.ListarTodosAsync();
    }
}
