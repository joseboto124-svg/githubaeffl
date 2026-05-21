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

    private async Task<Paciente?> GetPacienteActual()
    {
        var numeroUtente = User.Identity!.Name;
        return await _context.Pacientes
            .Include(p => p.Consultas).ThenInclude(c => c.Dentista).ThenInclude(d => d!.Especialidade)
            .FirstOrDefaultAsync(p => p.NumeroUtente == numeroUtente);
    }

    public async Task<IActionResult> Index()
    {
        var paciente = await GetPacienteActual();
        if (paciente is null) return View("SemCadastro");
        return View(paciente);
    }

    public async Task<IActionResult> EditarDados()
    {
        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(p => p.NumeroUtente == User.Identity!.Name);
        if (paciente is null) return View("SemCadastro");
        return View(paciente);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarDados(Paciente paciente)
    {
        var original = await _context.Pacientes
            .FirstOrDefaultAsync(p => p.NumeroUtente == User.Identity!.Name);
        if (original is null) return View("SemCadastro");

        original.Nome = paciente.Nome;
        original.Telefone = paciente.Telefone;
        original.Morada = paciente.Morada;
        original.DataNascimento = paciente.DataNascimento;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Dados actualizados com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
