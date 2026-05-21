using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaDentistas.Data;
using ClinicaDentistas.Models;

namespace ClinicaDentistas.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Paciente"))
            return RedirectToAction("Index", "MinhaConta");

        // Visitante não autenticado → landing page pública
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            var vm = new LandingViewModel
            {
                Especialidades = await _context.Especialidades.ToListAsync(),
                Dentistas = await _context.Dentistas.Include(d => d.Especialidade).OrderBy(d => d.Nome).ToListAsync()
            };
            return View("Landing", vm);
        }

        // Staff autenticado → dashboard
        ViewBag.TotalDentistas = await _context.Dentistas.CountAsync();
        ViewBag.TotalEspecialidades = await _context.Especialidades.CountAsync();
        ViewBag.TotalPacientes = await _context.Pacientes.CountAsync();
        ViewBag.TotalConsultas = await _context.Consultas.CountAsync();

        var proximasConsultas = await _context.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Dentista)
            .Where(c => c.DataHora >= DateTime.Now &&
                        (c.Status == StatusConsulta.Agendada || c.Status == StatusConsulta.Confirmada))
            .OrderBy(c => c.DataHora)
            .Take(5)
            .ToListAsync();

        return View(proximasConsultas);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
