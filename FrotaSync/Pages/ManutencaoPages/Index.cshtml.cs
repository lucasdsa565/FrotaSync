using FrotaSync.Models;
using FrotaSync.Models.Enums;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.ManutencaoPages;

[Authorize(Roles = "Operador/Mecânico")]
public class IndexModel : PageModel
{
    private readonly ManutencaoService _manutencaoService;

    /// <summary>Inicializa a página de consulta de manutenções.</summary>
    public IndexModel(ManutencaoService manutencaoService)
    {
        _manutencaoService = manutencaoService;
    }

    public IList<Manutencao> Manutencoes { get; set; } = new List<Manutencao>();

    // Carrega as manutenções para consulta e acompanhamento.
    public async Task OnGetAsync()
    {
        Manutencoes = await _manutencaoService.ListarTodosAsync();
    }

    // Recebe a ação do usuário para iniciar uma manutenção aguardando atendimento.
    public async Task<IActionResult> OnPostIniciarAsync(Guid id)
    {
        var resultado = await _manutencaoService.IniciarAsync(id);
        TempData[resultado.Sucesso ? "Sucesso" : "Erro"] = resultado.Sucesso ? "Manutenção iniciada com sucesso!" : resultado.Erro;
        return RedirectToPage();
    }

    // Recebe a ação do usuário para concluir uma manutenção em andamento.
    public async Task<IActionResult> OnPostConcluirAsync(Guid id)
    {
        var resultado = await _manutencaoService.ConcluirAsync(id);
        TempData[resultado.Sucesso ? "Sucesso" : "Erro"] = resultado.Sucesso ? "Manutenção concluída com sucesso!" : resultado.Erro;
        return RedirectToPage();
    }
}
