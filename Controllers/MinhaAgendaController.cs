using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize(Roles = "Dentista")]
public class MinhaAgendaController : Controller
{
    private readonly ApplicationDbContext _context;

    public MinhaAgendaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var dentista = await _context.Dentistas
            .FirstOrDefaultAsync(d => d.Email == User.Identity!.Name);

        if (dentista is null)
        {
            ViewBag.Erro = "Não foi encontrado um registo de dentista associado à sua conta. Contacte o administrador.";
            return View(new List<Consulta>());
        }

        ViewBag.DentistaNome = dentista.Nome;

        var consultas = await _context.Consultas
            .Include(c => c.Paciente)
            .Where(c => c.DentistaId == dentista.Id)
            .OrderByDescending(c => c.DataHora)
            .ToListAsync();

        return View(consultas);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarRealizada(int id)
    {
        var dentista = await _context.Dentistas
            .FirstOrDefaultAsync(d => d.Email == User.Identity!.Name);

        if (dentista is null) return Forbid();

        var consulta = await _context.Consultas
            .FirstOrDefaultAsync(c => c.Id == id && c.DentistaId == dentista.Id);

        if (consulta is null) return NotFound();

        consulta.Status = StatusConsulta.Realizada;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Consulta marcada como Realizada.";
        return RedirectToAction(nameof(Index));
    }
}
