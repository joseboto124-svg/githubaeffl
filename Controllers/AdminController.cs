using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _userManager.Users.ToListAsync();
        var lista = new List<UsuarioViewModel>();

        foreach (var u in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(u);
            lista.Add(new UsuarioViewModel
            {
                Id = u.Id,
                Email = u.Email ?? "",
                Role = roles.FirstOrDefault() ?? "Sem role"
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

        if (!ModelState.IsValid) return View(vm);

        var user = new IdentityUser { UserName = vm.Email, Email = vm.Email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, vm.Senha);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, vm.Role);
        TempData["Sucesso"] = $"Usuário {vm.Email} criado com role {vm.Role}.";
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
            Email = user.Email ?? "",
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

        TempData["Sucesso"] = $"Role de {user.Email} atualizado para {vm.Role}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId)
        {
            TempData["Erro"] = "Você não pode excluir sua própria conta.";
            return RedirectToAction(nameof(Index));
        }

        await _userManager.DeleteAsync(user);
        TempData["Sucesso"] = $"Usuário {user.Email} excluído.";
        return RedirectToAction(nameof(Index));
    }
}
