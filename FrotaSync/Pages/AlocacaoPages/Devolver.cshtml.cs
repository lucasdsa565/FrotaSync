using FrotaSync.Models;
using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.AlocacaoPages;

[Authorize(Roles = "Gestor de Frota")]
public class DevolverModel : PageModel
{
    private readonly AlocacaoService _alocacaoService;

    /// <summary>Inicializa a página de devolução de alocações.</summary>
    public DevolverModel(AlocacaoService alocacaoService)
    {
        _alocacaoService = alocacaoService;
    }

    public Alocacao Alocacao { get; set; } = default!;

    [BindProperty]
    public AlocacaoInputModel Input { get; set; } = new();

    // Carrega a alocação selecionada e preenche a quilometragem atual.
    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var alocacao = await _alocacaoService.BuscarPorIdAsync(id.Value);

        if (alocacao == null)
        {
            return NotFound();
        }

        Alocacao = alocacao;
        Input.QuilometragemFinal = alocacao.Veiculo.Quilometragem;
        return Page();
    }

    // Recebe a devolução e conclui a alocação com a quilometragem informada.
    public async Task<IActionResult> OnPostAsync(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var alocacao = await _alocacaoService.BuscarPorIdAsync(id.Value);

        if (alocacao == null)
        {
            return NotFound();
        }

        if (Input.QuilometragemFinal == null || Input.QuilometragemFinal < 0)
        {
            Alocacao = alocacao;
            ModelState.AddModelError("Input.QuilometragemFinal", "Informe uma quilometragem válida.");
            return Page();
        }

        var resultado = await _alocacaoService.DevolverAsync(id.Value, Input.QuilometragemFinal.Value);

        if (!resultado.Sucesso)
        {
            ModelState.AddModelError("Input.QuilometragemFinal", resultado.Erro!);
            Alocacao = alocacao;
            return Page();
        }

        TempData["Sucesso"] = "Veículo devolvido com sucesso!";
        return RedirectToPage("./Index");
    }
}
