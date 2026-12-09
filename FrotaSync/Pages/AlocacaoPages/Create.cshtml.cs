using FrotaSync.Data;
using FrotaSync.Models;
using FrotaSync.Models.InputModels;
using FrotaSync.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FrotaSync.Pages.AlocacaoPages;

[Authorize(Roles = "Gestor de Frota")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly AlocacaoService _alocacaoService;

    /// <summary>Inicializa a página de criação de alocações.</summary>
    public CreateModel(ApplicationDbContext context, AlocacaoService alocacaoService)
    {
        _context = context;
        _alocacaoService = alocacaoService;
    }

    [BindProperty]
    public AlocacaoInputModel Input { get; set; } = new();

    public IList<Veiculo> VeiculosDisponiveis { get; set; } = new List<Veiculo>();
    public IList<Motorista> Motoristas { get; set; } = new List<Motorista>();

    // Carrega as opções necessárias para o formulário de nova alocação.
    public async Task OnGetAsync()
    {
        await CarregarOpcoesAsync();
    }

    // Recebe o formulário e tenta criar a alocação após validar os dados.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarOpcoesAsync();
            return Page();
        }

        var resultado = await _alocacaoService.CriarAsync(Input);

        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.Erro!);
            await CarregarOpcoesAsync();
            return Page();
        }

        TempData["Sucesso"] = "Alocação criada com sucesso!";
        return RedirectToPage("./Index");
    }

    // Carrega veículos disponíveis e motoristas para os campos de seleção.
    private async Task CarregarOpcoesAsync()
    {
        VeiculosDisponiveis = await _context.Veiculos
            .Where(v => v.Status == Models.Enums.StatusVeiculo.DISPONIVEL)
            .OrderBy(v => v.Placa)
            .ToListAsync();
        Motoristas = await _context.Motoristas
            .OrderBy(m => m.Nome)
            .ToListAsync();
    }
}
