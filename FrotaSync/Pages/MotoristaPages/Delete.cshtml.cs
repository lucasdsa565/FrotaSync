using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.MotoristaPages;

[Authorize(Roles = "Gestor de Frota")]
public class DeleteModel : PageModel
{
    private readonly MotoristaService _motoristaService;

    /// <summary>Inicializa a página de exclusão de motoristas.</summary>
    public DeleteModel(MotoristaService motoristaService)
    {
        _motoristaService = motoristaService;
    }

    public Motorista Motorista { get; set; } = default!;

    // Carrega os dados do motorista selecionado para confirmação da exclusão.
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

    // Recebe a confirmação e tenta excluir o motorista selecionado.
    public async Task<IActionResult> OnPostAsync(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        if (!await _motoristaService.ExcluirAsync(id.Value))
        {
            TempData["Erro"] = "Não foi possível excluir o motorista.";
            return RedirectToPage("./Index");
        }

        TempData["Sucesso"] = "Motorista excluído com sucesso!";
        return RedirectToPage("./Index");
    }
}
