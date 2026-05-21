using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
    private readonly UserManager<IdentityUser> _userManager;

    public DentistasController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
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

        // Criar acesso automático se o e-mail ainda não tiver login
        if (!string.IsNullOrWhiteSpace(dentista.Email))
        {
            var existe = await _userManager.FindByNameAsync(dentista.Email);
            if (existe is null)
            {
                var user = new IdentityUser
                {
                    UserName = dentista.Email,
                    Email = dentista.Email,
                    EmailConfirmed = true
                };
                var cedula = new string(dentista.CedulaProfissional.Where(char.IsLetterOrDigit).ToArray());
                var senhaTemp = $"Dentista@{cedula}";
                var result = await _userManager.CreateAsync(user, senhaTemp);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Dentista");
                    TempData["Sucesso"] = $"Dentista criado. Acesso gerado — Login: {dentista.Email} | Senha provisória: {senhaTemp}";
                }
                else
                {
                    TempData["Aviso"] = $"Dentista criado, mas não foi possível criar o acesso: {string.Join("; ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["Aviso"] = $"Dentista criado. Já existe um acesso com o e-mail {dentista.Email}.";
            }
        }
        else
        {
            TempData["Aviso"] = "Dentista criado sem e-mail — não foi possível criar acesso automático. Defina um e-mail e crie o acesso manualmente em Utilizadores.";
        }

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
