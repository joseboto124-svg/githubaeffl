using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize]
public class PacientesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PacientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Pacientes.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var paciente = await _context.Pacientes
            .Include(p => p.Consultas).ThenInclude(c => c.Dentista)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (paciente is null) return NotFound();
        return View(paciente);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Paciente paciente)
    {
        if (!ModelState.IsValid) return View(paciente);
        _context.Add(paciente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is null) return NotFound();
        return View(paciente);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Paciente paciente)
    {
        if (id != paciente.Id) return NotFound();
        if (!ModelState.IsValid) return View(paciente);
        try
        {
            _context.Update(paciente);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Pacientes.Any(p => p.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
        if (paciente is null) return NotFound();
        return View(paciente);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is not null) _context.Pacientes.Remove(paciente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
