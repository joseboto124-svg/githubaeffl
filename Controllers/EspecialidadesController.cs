using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize]
public class EspecialidadesController : Controller
{
    private readonly ApplicationDbContext _context;

    public EspecialidadesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Especialidades.Include(e => e.Dentistas).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var especialidade = await _context.Especialidades
            .Include(e => e.Dentistas)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (especialidade is null) return NotFound();
        return View(especialidade);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Especialidade especialidade)
    {
        if (!ModelState.IsValid) return View(especialidade);
        _context.Add(especialidade);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var especialidade = await _context.Especialidades.FindAsync(id);
        if (especialidade is null) return NotFound();
        return View(especialidade);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Especialidade especialidade)
    {
        if (id != especialidade.Id) return NotFound();
        if (!ModelState.IsValid) return View(especialidade);
        try
        {
            _context.Update(especialidade);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Especialidades.Any(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var especialidade = await _context.Especialidades.FirstOrDefaultAsync(e => e.Id == id);
        if (especialidade is null) return NotFound();
        return View(especialidade);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var especialidade = await _context.Especialidades.FindAsync(id);
        if (especialidade is not null) _context.Especialidades.Remove(especialidade);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
