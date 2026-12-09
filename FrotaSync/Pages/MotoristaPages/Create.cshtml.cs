using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.MotoristaPages;

[Authorize(Roles = "Gestor de Frota")]
public class CreateModel : PageModel
{
    private readonly MotoristaService _motoristaService;

    /// <summary>Inicializa a página de criação de motoristas.</summary>
    public CreateModel(MotoristaService motoristaService)
    {
        _motoristaService = motoristaService;
    }

    [BindProperty]
    public MotoristaInputModel Input { get; set; } = new();

    // Exibe o formulário de cadastro de motorista.
    public IActionResult OnGet()
    {
        return Page();
    }

    // Recebe o formulário e cadastra o motorista após validar a CNH.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _motoristaService.CnhExisteAsync(Input.CNH))
        {
            ModelState.AddModelError("Input.CNH", "Já existe um motorista cadastrado com essa CNH.");
            return Page();
        }

        await _motoristaService.CadastrarAsync(Input);
        TempData["Sucesso"] = "Motorista cadastrado com sucesso!";
        return RedirectToPage("./Index");
    }
}
