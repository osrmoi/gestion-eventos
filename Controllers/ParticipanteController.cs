using Eventos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Controllers
{
    public class ParticipanteController : Controller
    {

        private readonly GestionEventosContext _context;

        public ParticipanteController(GestionEventosContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var participantes = await _context.Participantes
                .Where(p => p.Status == true)
                .ToListAsync();
            return View(participantes);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participante = await _context.Participantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (participante == null)
            {
                return NotFound();
            }

            return View(participante);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Participante participante)
        {
            if (ModelState.IsValid)
            {
                // Buscamos si ya existe alguien con ese correo (incluso eliminado)
                var existente = await _context.Participantes
                    .FirstOrDefaultAsync(p => p.Email == participante.Email);

                if (existente != null)
                {
                    if (existente.Status == false)
                    {
                        // Si existe pero está eliminado (Status = 0), lo mandamos a la vista
                        ViewBag.ParticipanteExistente = existente;
                        return View(participante);
                    }
                    else
                    {
                        // Si existe y está activo, es un error normal
                        ModelState.AddModelError("Email", "Este correo electrónico ya está registrado y activo.");
                        return View(participante);
                    }
                }

                participante.FechaRegistro = DateTime.Now;
                participante.Status = true;

                _context.Add(participante);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(participante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivar(int id)
        {
            var participante = await _context.Participantes.FindAsync(id);
            if (participante != null)
            {
                participante.Status = true;
                _context.Update(participante);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reemplazar(int id, string nuevoNombre, string nuevoTelefono)
        {
            var participante = await _context.Participantes.FindAsync(id);
            if (participante != null)
            {
                // Actualizamos sus datos con los nuevos y lo reactivamos
                participante.NombreCompleto = nuevoNombre;
                participante.Telefono = nuevoTelefono;
                participante.Status = true;

                _context.Update(participante);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participante = await _context.Participantes.FindAsync(id);

            if (participante == null)
            {
                return NotFound();
            }

            return View(participante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Participante participante)
        {
            if (id != participante.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(participante);
            }

            bool emailExisteEnOtro = await _context.Participantes
                .AnyAsync(p => p.Email == participante.Email && p.Id != id);

            if (emailExisteEnOtro)
            {
                ModelState.AddModelError("Email", "Este correo electrónico ya está siendo usado por otro participante.");
                return View(participante);
            }

            try
            {
                _context.Update(participante);
                await _context.SaveChangesAsync();

            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ParticipanteExists(participante.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var participante = await _context.Participantes
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (participante == null)
            {
                return NotFound();
            }

            return View(participante);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var participante = await _context.Participantes.FindAsync(id);

            if (participante != null)
            {
                participante.Status = false;
                _context.Update(participante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ParticipanteExists(int id)
        {
            return _context.Participantes.Any(e => e.Id == id);
        }
    }
}
