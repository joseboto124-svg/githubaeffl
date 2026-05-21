using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize]
public class PacientesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public PacientesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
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

        // Criar acesso automático se ainda não existir
        var existe = await _userManager.FindByNameAsync(paciente.NumeroUtente);
        if (existe is null)
        {
            var user = new IdentityUser
            {
                UserName = paciente.NumeroUtente,
                Email = $"{paciente.NumeroUtente}@utente.clinica.local",
                EmailConfirmed = true
            };
            var senhaTemp = $"Utente@{paciente.NumeroUtente}";
            var result = await _userManager.CreateAsync(user, senhaTemp);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Paciente");
                TempData["Sucesso"] = $"Paciente criado. Acesso gerado — Nº Utente: {paciente.NumeroUtente} | Senha provisória: {senhaTemp}";
            }
            else
            {
                TempData["Aviso"] = $"Paciente criado, mas não foi possível criar o acesso: {string.Join("; ", result.Errors.Select(e => e.Description))}";
            }
        }
        else
        {
            TempData["Aviso"] = $"Paciente criado. Já existe um acesso com o Nº de Utente {paciente.NumeroUtente}.";
        }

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
