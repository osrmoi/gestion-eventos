using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eventos.Models;

namespace Eventos.Controllers;

public class HomeController : Controller
{
    private readonly GestionEventosContext _context;

    public HomeController(GestionEventosContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetEventosCalendario()
    {
        // Consultamos los eventos activos
        var eventosBD = await _context.Eventos
            .Where(e => e.Status == true)
            .ToListAsync();

        // Transformamos la lista de C# a una estructura de objetos
        // usando los nombres de variables exactos que exige FullCalendar.
        var eventosCalendario = eventosBD.Select(e => new
        {
            id = e.Id,
            title = e.Nombre,
            start = e.Fecha.ToString("yyyy-MM-ddTHH:mm:ss"),
            url = Url.Action("GestionarInscritos", "Evento", new { id = e.Id }),
            color = e.Estado == "Cancelado" ? "#dc3545" : (e.Estado == "Finalizado" ? "#6c757d" : "#11d41b")
        });

        // Devolvemos el resultado 
        return Json(eventosCalendario);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
