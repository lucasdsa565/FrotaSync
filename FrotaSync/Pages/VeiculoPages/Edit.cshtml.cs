using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrotaSync.Pages.VeiculoPages;

[Authorize(Roles = "Gestor de Frota")]
public class EditModel : PageModel
{
    private readonly VeiculoService _veiculoService;

    /// <summary>Inicializa a página de edição de veículos.</summary>
    public EditModel(VeiculoService veiculoService)
    {
        _veiculoService = veiculoService;
    }

    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    public VeiculoInputModel Input { get; set; } = new();

    // Carrega os dados do veículo selecionado para edição.
    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veiculo = await _veiculoService.BuscarPorIdAsync(id.Value);

        if (veiculo == null)
        {
            return NotFound();
        }

        Id = veiculo.Id;

        Input = new VeiculoInputModel
        {
            Placa = veiculo.Placa,
            Modelo = veiculo.Modelo,
            Ano = veiculo.Ano,
            Quilometragem = veiculo.Quilometragem,
            CategoriaExigida = veiculo.CategoriaExigida
        };

        return Page();
    }

    // Recebe o formulário e atualiza o veículo após validar seus dados.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _veiculoService.PlacaExisteAsync(Input.Placa, Id))
        {
            ModelState.AddModelError("Input.Placa",
                "Já existe outro veículo cadastrado com essa placa.");

            return Page();
        }

        var atualizado = await _veiculoService.AtualizarAsync(Id, Input);

        if (!atualizado)
        {
            return NotFound();
        }

        TempData["Sucesso"] = "Veículo atualizado com sucesso!";

        return RedirectToPage("./Index");
    }
}

