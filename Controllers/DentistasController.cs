using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize]
public class DentistasController : Controller
{
    private readonly ApplicationDbContext _context;

    public DentistasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var dentistas = await _context.Dentistas
            .Include(d => d.Especialidade)
            .ToListAsync();
        return View(dentistas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var dentista = await _context.Dentistas
            .Include(d => d.Especialidade)
            .Include(d => d.Consultas).ThenInclude(c => c.Paciente)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (dentista is null) return NotFound();
        return View(dentista);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        ViewData["EspecialidadeId"] = new SelectList(_context.Especialidades, "Id", "Nome");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Dentista dentista)
    {
        if (!ModelState.IsValid)
        {
            ViewData["EspecialidadeId"] = new SelectList(_context.Especialidades, "Id", "Nome", dentista.EspecialidadeId);
            return View(dentista);
        }
        _context.Add(dentista);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var dentista = await _context.Dentistas.FindAsync(id);
        if (dentista is null) return NotFound();
        ViewData["EspecialidadeId"] = new SelectList(_context.Especialidades, "Id", "Nome", dentista.EspecialidadeId);
        return View(dentista);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Dentista dentista)
    {
        if (id != dentista.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["EspecialidadeId"] = new SelectList(_context.Especialidades, "Id", "Nome", dentista.EspecialidadeId);
            return View(dentista);
        }
        try
        {
            _context.Update(dentista);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Dentistas.Any(d => d.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var dentista = await _context.Dentistas
            .Include(d => d.Especialidade)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (dentista is null) return NotFound();
        return View(dentista);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dentista = await _context.Dentistas.FindAsync(id);
        if (dentista is not null) _context.Dentistas.Remove(dentista);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
