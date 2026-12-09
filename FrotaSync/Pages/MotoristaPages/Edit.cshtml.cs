using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.MotoristaPages;

[Authorize(Roles = "Gestor de Frota")]
public class EditModel : PageModel
{
    private readonly MotoristaService _motoristaService;

    /// <summary>Inicializa a página de edição de motoristas.</summary>
    public EditModel(MotoristaService motoristaService)
    {
        _motoristaService = motoristaService;
    }

    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    public MotoristaInputModel Input { get; set; } = new();

    // Carrega os dados do motorista selecionado para edição.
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

        Id = motorista.Id;
        Input = new MotoristaInputModel
        {
            Nome = motorista.Nome,
            CNH = motorista.CNH,
            CategoriaCNH = motorista.CategoriaCNH,
            ValidadeCNH = motorista.ValidadeCNH
        };

        return Page();
    }

    // Recebe o formulário e atualiza o motorista após validar seus dados.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _motoristaService.CnhExisteAsync(Input.CNH, Id))
        {
            ModelState.AddModelError("Input.CNH", "Já existe outro motorista cadastrado com essa CNH.");
            return Page();
        }

        if (!await _motoristaService.AtualizarAsync(Id, Input))
        {
            return NotFound();
        }

        TempData["Sucesso"] = "Motorista atualizado com sucesso!";
        return RedirectToPage("./Index");
    }
}
