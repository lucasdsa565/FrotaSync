using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.VeiculoPages;

[Authorize(Roles = "Gestor de Frota")]
public class CreateModel : PageModel
{
    private readonly VeiculoService _veiculoService;

    /// <summary>Inicializa a página de criação de veículos.</summary>
    public CreateModel(VeiculoService veiculoService)
    {
        _veiculoService = veiculoService;
    }

    [BindProperty]
    public VeiculoInputModel Input { get; set; } = new();

    // Exibe o formulário de cadastro de veículo.
    public IActionResult OnGet()
    {
        return Page();
    }

    // Recebe o formulário e cadastra o veículo após validar a placa e os dados.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _veiculoService.PlacaExisteAsync(Input.Placa))
        {
            ModelState.AddModelError(
                "Input.Placa",
                "Já existe um veículo cadastrado com essa placa."
            );

            return Page();
        }

        await _veiculoService.CadastrarAsync(Input);

        TempData["Sucesso"] = "Veículo cadastrado com sucesso!";

        return RedirectToPage("./Index");
    }
}