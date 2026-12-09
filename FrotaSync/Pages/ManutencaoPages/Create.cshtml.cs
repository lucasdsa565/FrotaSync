using FrotaSync.Data;
using FrotaSync.Models;
using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Pages.ManutencaoPages;

[Authorize(Roles = "Operador/Mecânico")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ManutencaoService _manutencaoService;

    /// <summary>Inicializa a página de solicitação de manutenções.</summary>
    public CreateModel(ApplicationDbContext context, ManutencaoService manutencaoService)
    {
        _context = context;
        _manutencaoService = manutencaoService;
    }

    [BindProperty]
    public ManutencaoInputModel Input { get; set; } = new();

    public IList<Veiculo> Veiculos { get; set; } = new List<Veiculo>();

    // Carrega os veículos disponíveis para o formulário de manutenção.
    public async Task OnGetAsync()
    {
        await CarregarVeiculosAsync();
    }

    // Recebe o formulário e solicita a manutenção após validar os dados.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarVeiculosAsync();
            return Page();
        }

        var resultado = await _manutencaoService.SolicitarAsync(Input);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.Erro!);
            await CarregarVeiculosAsync();
            return Page();
        }

        TempData["Sucesso"] = "Manutenção solicitada com sucesso!";
        return RedirectToPage("./Index");
    }

    // Carrega os veículos que podem ser selecionados para manutenção.
    private async Task CarregarVeiculosAsync()
    {
        Veiculos = await _context.Veiculos
            .Where(v => v.Status != Models.Enums.StatusVeiculo.EM_USO)
            .OrderBy(v => v.Placa)
            .ToListAsync();
    }
}
