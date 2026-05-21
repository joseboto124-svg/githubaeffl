using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize(Roles = "Paciente")]
public class MinhaContaController : Controller
{
    private readonly ApplicationDbContext _context;

    public MinhaContaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var email = User.Identity!.Name;
        var paciente = await _context.Pacientes
            .Include(p => p.Consultas).ThenInclude(c => c.Dentista).ThenInclude(d => d!.Especialidade)
            .FirstOrDefaultAsync(p => p.Email == email);

        if (paciente is null)
            return View("SemCadastro");

        return View(paciente);
    }

    public async Task<IActionResult> EditarDados()
    {
        var email = User.Identity!.Name;
        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Email == email);
        if (paciente is null) return View("SemCadastro");
        return View(paciente);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarDados(Paciente paciente)
    {
        var email = User.Identity!.Name;
        var original = await _context.Pacientes.FirstOrDefaultAsync(p => p.Email == email);
        if (original is null) return View("SemCadastro");

        // paciente só pode editar os seus próprios campos, não o e-mail
        original.Nome = paciente.Nome;
        original.Telefone = paciente.Telefone;
        original.Endereco = paciente.Endereco;
        original.DataNascimento = paciente.DataNascimento;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Dados atualizados com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
