using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize]
public class ConsultasController : Controller
{
    private readonly ApplicationDbContext _context;

    public ConsultasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var consultas = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Dentista)
            .OrderByDescending(c => c.DataHora)
            .ToListAsync();
        return View(consultas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var consulta = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Dentista).ThenInclude(d => d!.Especialidade)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta is null) return NotFound();
        return View(consulta);
    }

    public IActionResult Create()
    {
        ViewData["PacienteId"] = new SelectList(_context.Pacientes, "Id", "Nome");
        ViewData["DentistaId"] = new SelectList(_context.Dentistas, "Id", "Nome");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Consulta consulta)
    {
        if (!ModelState.IsValid)
        {
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "Id", "Nome", consulta.PacienteId);
            ViewData["DentistaId"] = new SelectList(_context.Dentistas, "Id", "Nome", consulta.DentistaId);
            return View(consulta);
        }
        _context.Add(consulta);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var consulta = await _context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound();
        ViewData["PacienteId"] = new SelectList(_context.Pacientes, "Id", "Nome", consulta.PacienteId);
        ViewData["DentistaId"] = new SelectList(_context.Dentistas, "Id", "Nome", consulta.DentistaId);
        return View(consulta);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Consulta consulta)
    {
        if (id != consulta.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "Id", "Nome", consulta.PacienteId);
            ViewData["DentistaId"] = new SelectList(_context.Dentistas, "Id", "Nome", consulta.DentistaId);
            return View(consulta);
        }
        try
        {
            _context.Update(consulta);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Consultas.Any(c => c.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var consulta = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Dentista)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta is null) return NotFound();
        return View(consulta);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var consulta = await _context.Consultas.FindAsync(id);
        if (consulta is not null) _context.Consultas.Remove(consulta);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
