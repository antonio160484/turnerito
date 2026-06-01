using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using turnerito_mvc.Data;
using turnerito_mvc.Models;

namespace turnerito_mvc.Controllers
{
    public class TurnoController : Controller
    {
        private readonly TurneritoDbContext _context;

        public TurnoController(TurneritoDbContext context)
        {
            _context = context;
        }

        // GET: Turno
        public async Task<IActionResult> Index()
        {
            var turneritoDbContext = _context.Turnos.Include(t => t.Profesional);
            
            return View(await turneritoDbContext.ToListAsync());
        }

        // GET: Turno/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos
                .Include(t => t.Profesional)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        // GET: Turno/Create
        public IActionResult Create()
        {
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id");
            ViewBag.Servicios = new SelectList(_context.Servicios, "Id", "Nombre");
            return View();
        }

        // POST: Turno/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Turno turno)
        {



            if (ModelState.IsValid)
            {
                _context.Add(turno);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id", turno.ProfesionalId);
            return View(turno);
        }

        // GET: Turno/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos.FindAsync(id);
            if (turno == null)
            {
                return NotFound();
            }
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id", turno.ProfesionalId);
            return View(turno);
        }

        // POST: Turno/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  Turno turno)
        {
            if (id != turno.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turno);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurnoExists(turno.Id))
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
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id", turno.ProfesionalId);
            return View(turno);
        }

        // GET: Turno/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turno = await _context.Turnos
                .Include(t => t.Profesional)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turno == null)
            {
                return NotFound();
            }

            return View(turno);
        }

        // POST: Turno/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turno = await _context.Turnos.FindAsync(id);
            if (turno != null)
            {
                _context.Turnos.Remove(turno);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TurnoExists(int id)
        {
            return _context.Turnos.Any(e => e.Id == id);
        }

        // Mover el método ObtenerHorariosDisponibles fuera de Create y declararlo como acción del controlador

        [HttpGet]
        public JsonResult ObtenerHorariosDisponibles(DateTime fecha)
        {
            // 1. Averiguamos qué día de la semana seleccionó el cliente (ej: Wednesday)
            DayOfWeek diaSemana = fecha.DayOfWeek;

            // 2. Vamos a la BD a buscar la configuración de atención para ese día específico
            var configuracionHorario = _context.HorariosAtencion
                .FirstOrDefault(h => h.Dia == diaSemana);

            // CONTROL DE SEGURIDAD: Si ese día no trabaja (ej: un Domingo), devolvemos lista vacía
            if (configuracionHorario == null)
            {
                return Json(new List<string>());
            }

            // 3. Usamos los datos reales de la BD para el ciclo en memoria
            var horariosDelDia = new List<TimeSpan>();
            TimeSpan horaInicio = configuracionHorario.HoraInicio; // <-- Dinámico desde BD
            TimeSpan horaFin = configuracionHorario.HoraFin;       // <-- Dinámico desde BD

            while (horaInicio < horaFin)
            {
                horariosDelDia.Add(horaInicio);
                horaInicio = horaInicio.Add(TimeSpan.FromMinutes(60));
            }

            // 4. Buscamos los turnos ya ocupados para esa fecha
            var ocupados = _context.Turnos
                .Where(t => t.FechaHora.Date == fecha.Date)
                .Select(t => t.FechaHora.TimeOfDay)
                .ToList();

            // 5. Filtramos
            var disponibles = horariosDelDia.Except(ocupados)
                .Select(h => h.ToString(@"hh\:mm"))
                .ToList();

            return Json(disponibles);
        }
    }
}
