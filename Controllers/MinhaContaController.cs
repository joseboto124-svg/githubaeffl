using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

    public async Task<IActionResult> NovaConsulta()
    {
        await PopularViewBagConsulta();
        return View(new NovaConsultaViewModel { DataHora = DateTime.Now.AddDays(1).Date.AddHours(9) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> NovaConsulta(NovaConsultaViewModel vm)
    {
        if (vm.DataHora <= DateTime.Now)
            ModelState.AddModelError("DataHora", "A data e hora devem ser no futuro.");

        if (!ModelState.IsValid)
        {
            await PopularViewBagConsulta(vm.EspecialidadeId);
            return View(vm);
        }

        var paciente = await _context.Pacientes
            .FirstOrDefaultAsync(p => p.NumeroUtente == User.Identity!.Name);
        if (paciente is null) return View("SemCadastro");

        _context.Add(new Consulta
        {
            PacienteId = paciente.Id,
            DentistaId = vm.DentistaId,
            DataHora = vm.DataHora,
            Status = StatusConsulta.Agendada,
            Observacoes = vm.Observacoes
        });
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Consulta solicitada com sucesso. Aguarde confirmação da clínica.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopularViewBagConsulta(int? especialidadeId = null)
    {
        var especialidades = await _context.Especialidades.OrderBy(e => e.Nome).ToListAsync();
        var dentistas = await _context.Dentistas.Include(d => d.Especialidade).OrderBy(d => d.Nome).ToListAsync();

        ViewBag.Especialidades = new SelectList(especialidades, "Id", "Nome", especialidadeId);
        ViewBag.TodosDentistas = dentistas
            .Select(d => new { d.Id, d.Nome, especialidadeId = d.EspecialidadeId, especialidade = d.Especialidade?.Nome })
            .ToList();
        ViewBag.Dentistas = new SelectList(
            especialidadeId.HasValue ? dentistas.Where(d => d.EspecialidadeId == especialidadeId) : dentistas,
            "Id", "Nome");
    }
}
