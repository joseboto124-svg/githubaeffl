using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;

    public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _userManager.Users.ToListAsync();
        var pacientes = await _context.Pacientes.ToListAsync();
        var dentistas = await _context.Dentistas.ToListAsync();
        var lista = new List<UsuarioViewModel>();

        foreach (var u in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(u);
            var role = roles.FirstOrDefault() ?? "Sem perfil";

            var nome = role switch
            {
                "Paciente" => pacientes.FirstOrDefault(p => p.NumeroUtente == u.UserName)?.Nome ?? "—",
                "Dentista" => dentistas.FirstOrDefault(d => d.Email == u.Email)?.Nome ?? "—",
                _ => "—"
            };

            lista.Add(new UsuarioViewModel
            {
                Id = u.Id,
                Login = u.UserName ?? "",
                Role = role,
                Nome = nome
            });
        }

        return View(lista);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new CriarUsuarioViewModel
        {
            RolesDisponiveis = await _roleManager.Roles.Select(r => r.Name!).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CriarUsuarioViewModel vm)
    {
        vm.RolesDisponiveis = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();

        bool isPaciente = vm.Role == "Paciente";

        if (isPaciente && string.IsNullOrWhiteSpace(vm.NumeroUtente))
            ModelState.AddModelError("NumeroUtente", "O Nº de Utente é obrigatório para pacientes.");

        if (!isPaciente && string.IsNullOrWhiteSpace(vm.Email))
            ModelState.AddModelError("Email", "O e-mail é obrigatório para utilizadores de staff.");

        if (!ModelState.IsValid) return View(vm);

        IdentityUser user;
        if (isPaciente)
        {
            user = new IdentityUser
            {
                UserName = vm.NumeroUtente,
                Email = $"{vm.NumeroUtente}@utente.clinica.local",
                EmailConfirmed = true
            };
        }
        else
        {
            user = new IdentityUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                EmailConfirmed = true
            };
        }

        var result = await _userManager.CreateAsync(user, vm.Senha);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, vm.Role);
        var loginDisplay = isPaciente ? $"Nº Utente {vm.NumeroUtente}" : vm.Email;
        TempData["Sucesso"] = $"Utilizador {loginDisplay} criado com perfil {vm.Role}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var vm = new EditarUsuarioViewModel
        {
            Id = user.Id,
            Login = user.UserName ?? "",
            Role = roles.FirstOrDefault() ?? "",
            RolesDisponiveis = await _roleManager.Roles.Select(r => r.Name!).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditarUsuarioViewModel vm)
    {
        vm.RolesDisponiveis = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();

        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByIdAsync(vm.Id);
        if (user is null) return NotFound();

        var rolesAtuais = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, rolesAtuais);
        await _userManager.AddToRoleAsync(user, vm.Role);

        TempData["Sucesso"] = $"Perfil de {user.UserName} actualizado para {vm.Role}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ResetSenha(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        return View(new ResetSenhaViewModel { Id = user.Id, Login = user.UserName ?? "" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetSenha(ResetSenhaViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByIdAsync(vm.Id);
        if (user is null) return NotFound();

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, vm.NovaSenha);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(vm);
        }

        TempData["Sucesso"] = $"Senha de {user.UserName} redefinida com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["Erro"] = "Não pode eliminar a sua própria conta.";
            return RedirectToAction(nameof(Index));
        }

        await _userManager.DeleteAsync(user);
        TempData["Sucesso"] = $"Utilizador {user.UserName} eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
