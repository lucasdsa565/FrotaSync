using FrotaSync.Models;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.VeiculoPages;

[Authorize(Roles = "Gestor de Frota")]
public class DeleteModel : PageModel
{
    private readonly VeiculoService _veiculoService;

    /// <summary>Inicializa a página de exclusão de veículos.</summary>
    public DeleteModel(VeiculoService veiculoService)
    {
        _veiculoService = veiculoService;
    }

    public Veiculo Veiculo { get; set; } = default!;

    // Carrega os dados do veículo selecionado para confirmação da exclusão.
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

    // Recebe a confirmação e tenta excluir o veículo selecionado.
    public async Task<IActionResult> OnPostAsync(Guid? id)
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

        bool excluido = await _veiculoService.ExcluirAsync(id.Value);

        if (!excluido)
        {
            TempData["Erro"] = "Não é possível excluir um veículo que não esteja disponível.";
            return RedirectToPage("./Index");
        }

        TempData["Sucesso"] = "Veículo excluído com sucesso!";

        return RedirectToPage("./Index");
    }
}
