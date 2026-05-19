using Eventos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Controllers
{
    public class EventoController : Controller
    {
        private readonly GestionEventosContext _context;

        public EventoController(GestionEventosContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var eventos = await _context.Eventos
                .Where(e => e.Status == true)
                .OrderBy(e => e.Fecha)
                .ToListAsync();

            return View(eventos);
        }

        [HttpGet]
        public IActionResult Create(string fecha)
        {
            // Esta línea limpia cualquier error previo
            ModelState.Clear();

            var evento = new Evento();

            // Si el calendario nos manda una fecha, intentamos convertirla y asignarla
            if (!string.IsNullOrEmpty(fecha))
            {
                if (DateTime.TryParse(fecha, out DateTime fechaParsed))
                {
                    evento.Fecha = fechaParsed;
                }
            }
            else
            {
                // Si entran al botón normal de "Nuevo Evento", ponemos la fecha/hora actual por defecto
                evento.Fecha = DateTime.Now;
            }

            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evento evento)
        {
            if (!ModelState.IsValid)
            {
                return View(evento);
            }

            evento.Status = true;
            _context.Add(evento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null || evento.Status == false)
            {
                return NotFound();
            }

            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Agregamos el parámetro confirmarReduccion
        public async Task<IActionResult> Edit(int id, Evento evento, bool confirmarReduccion = false)
        {
            if (id != evento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Verificamos la cantidad de inscritos actuales activos
                int inscritosActuales = await _context.Inscripciones
                    .CountAsync(i => i.EventoId == id && i.Status == true);

                // Si quieren reducir la capacidad a un número menor que los inscritos y NO han confirmado
                if (evento.CapacidadMaxima < inscritosActuales && !confirmarReduccion)
                {
                    ViewBag.ExcedeCapacidad = true;
                    ViewBag.InscritosActuales = inscritosActuales;
                    ViewBag.Excedente = inscritosActuales - evento.CapacidadMaxima;

                    // Retornamos la vista para mostrar la advertencia sin guardar nada aún
                    return View(evento);
                }

                try
                {
                    // Si aceptaron la eliminación automática
                    if (confirmarReduccion && evento.CapacidadMaxima < inscritosActuales)
                    {
                        int excedente = inscritosActuales - evento.CapacidadMaxima;

                        // Obtenemos los últimos inscritos (ordenando por fecha descendente y tomando el excedente)
                        var ultimosInscritos = await _context.Inscripciones
                            .Where(i => i.EventoId == id && i.Status == true)
                            .OrderByDescending(i => i.FechaInscripcion)
                            .Take(excedente)
                            .ToListAsync();

                        foreach (var inscripcion in ultimosInscritos)
                        {
                            inscripcion.Status = false;
                            _context.Update(inscripcion);
                        }
                    }

                    // Finalmente, guardamos la edición normal del evento
                    _context.Update(evento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventoExists(evento.Id))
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
            return View(evento);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(m => m.Id == id && m.Status == true);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento != null)
            {
                evento.Status = false;
                _context.Update(evento);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Muestra los detalles del evento, los participantes inscritos y el formulario para inscribir más
        [HttpGet]
        public async Task<IActionResult> GestionarInscritos(int? id, string buscarNombre, string buscarEmail)
        {
            if (id == null) return NotFound();

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id && e.Status == true);

            if (evento == null) return NotFound();

            var inscripciones = await _context.Inscripciones
                .Include(i => i.Participante)
                .Where(i => i.EventoId == id && i.Status == true)
                .ToListAsync();

            ViewBag.Inscripciones = inscripciones;

            int totalInscritos = inscripciones.Count;
            ViewBag.Lleno = totalInscritos >= evento.CapacidadMaxima;

            if (!ViewBag.Lleno)
            {
                var idsInscritos = inscripciones.Select(i => i.ParticipanteId).ToList();

                // Iniciamos la consulta base excluyendo a los ya inscritos
                var query = _context.Participantes
                    .Where(p => p.Status == true && !idsInscritos.Contains(p.Id))
                    .AsQueryable();

                bool hayBusqueda = !string.IsNullOrEmpty(buscarNombre) || !string.IsNullOrEmpty(buscarEmail);

                if (hayBusqueda)
                {
                    // Aplicamos filtros si el usuario escribió algo
                    if (!string.IsNullOrEmpty(buscarNombre))
                    {
                        query = query.Where(p => p.NombreCompleto.Contains(buscarNombre));
                    }
                    if (!string.IsNullOrEmpty(buscarEmail))
                    {
                        query = query.Where(p => p.Email.Contains(buscarEmail));
                    }

                    ViewBag.ResultadosBusqueda = await query.ToListAsync();
                }
                else
                {
                    // Si no hay búsqueda activa, pasamos una lista vacía para no mostrar a todos
                    ViewBag.ResultadosBusqueda = new List<Participante>();
                }

                // Conservamos los valores para que los inputs de la vista no se borren tras buscar
                ViewBag.BuscarNombre = buscarNombre;
                ViewBag.BuscarEmail = buscarEmail;
                ViewBag.HayBusqueda = hayBusqueda;
            }

            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscribir(int eventoId, int participanteId)
        {
            var evento = await _context.Eventos.FindAsync(eventoId);
            if (evento == null) return NotFound();

            // Validación de capacidad máxima (solo contamos los activos)
            int inscritosActuales = await _context.Inscripciones
                .CountAsync(i => i.EventoId == eventoId && i.Status == true);

            if (inscritosActuales >= evento.CapacidadMaxima)
            {
                TempData["Error"] = "El evento ya ha alcanzado su capacidad máxima.";
                return RedirectToAction(nameof(GestionarInscritos), new { id = eventoId });
            }

            // Buscamos si ya existe algún registro previo en la base de datos (sea activo o inactivo)
            var inscripcionExistente = await _context.Inscripciones
                .FirstOrDefaultAsync(i => i.EventoId == eventoId && i.ParticipanteId == participanteId);

            if (inscripcionExistente != null)
            {
                if (inscripcionExistente.Status == true)
                {
                    // Si ya está activo, es un error (doble inscripción)
                    TempData["Error"] = "El participante ya está inscrito en este evento.";
                    return RedirectToAction(nameof(GestionarInscritos), new { id = eventoId });
                }
                else
                {
                    // Si el status es false (había sido removido), simplemente lo reactivamos
                    inscripcionExistente.Status = true;
                    inscripcionExistente.FechaInscripcion = DateTime.Now; // Actualizamos a la fecha de hoy
                    inscripcionExistente.Asistio = false; // Reiniciamos asistencia por precaución

                    _context.Update(inscripcionExistente);
                    await _context.SaveChangesAsync();

                    TempData["Exito"] = "Participante reincorporado al evento correctamente.";
                    return RedirectToAction(nameof(GestionarInscritos), new { id = eventoId });
                }
            }

            // Si no existe ningún registro, entonces sí creamos uno totalmente nuevo
            var nuevaInscripcion = new Inscripcione
            {
                EventoId = eventoId,
                ParticipanteId = participanteId,
                FechaInscripcion = DateTime.Now,
                Asistio = false,
                Status = true
            };

            _context.Inscripciones.Add(nuevaInscripcion);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Participante inscrito correctamente.";
            return RedirectToAction(nameof(GestionarInscritos), new { id = eventoId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarInscripcion(int inscripcionId, int eventoId)
        {
            var inscripcion = await _context.Inscripciones.FindAsync(inscripcionId);

            if (inscripcion != null)
            {
                // Aplicamos Soft Delete a la inscripción
                inscripcion.Status = false;
                _context.Update(inscripcion);
                await _context.SaveChangesAsync();

                TempData["Exito"] = "Participante removido del evento correctamente.";
            }
            else
            {
                TempData["Error"] = "Hubo un problema al intentar remover al participante.";
            }

            // Recargamos la vista de gestión
            return RedirectToAction(nameof(GestionarInscritos), new { id = eventoId });
        }

        // Método invocado por JavaScript para guardar la asistencia en tiempo real
        [HttpPost]
        public async Task<IActionResult> ActualizarAsistencia(int inscripcionId, bool asistio)
        {
            var inscripcion = await _context.Inscripciones.FindAsync(inscripcionId);

            if (inscripcion != null)
            {
                // Actualizamos el valor al que tenga el checkbox
                inscripcion.Asistio = asistio;
                _context.Update(inscripcion);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        private bool EventoExists(int id)
        {
            return _context.Eventos.Any(e => e.Id == id);
        }
    }
}
