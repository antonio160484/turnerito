using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using turnerito_mvc.Data;
using turnerito_mvc.Models;

namespace turnerito_mvc.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HorarioAtencionController : Controller
    {
        private readonly TurneritoDbContext _context;

        public HorarioAtencionController(TurneritoDbContext context)
        {
            _context = context;
        }

        // GET: HorarioAtencion
        public async Task<IActionResult> Index()
        {
            var turneritoDbContext = _context.HorariosAtencion;
            return View(await turneritoDbContext.ToListAsync());
        }

        // GET: HorarioAtencion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioAtencion = await _context.HorariosAtencion
                .Include(h => h.Profesional)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (horarioAtencion == null)
            {
                return NotFound();
            }

            return View(horarioAtencion);
        }

        // GET: HorarioAtencion/Create
        public IActionResult Create()
        {
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id");
            ViewBag.DiaSemana = ObtenerDiasSemana();
            return View();
        }

        // POST: HorarioAtencion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HorarioAtencion horarioAtencion)
        {
            if (ModelState.IsValid)
            {
                //horarioAtencion.UsuarioId = "DEV";
                _context.Add(horarioAtencion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id", horarioAtencion.ProfesionalId  );
            ViewBag.DiaSemana = ObtenerDiasSemana(horarioAtencion.Dia);
            return View(horarioAtencion);
        }

        // GET: HorarioAtencion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioAtencion = await _context.HorariosAtencion.FindAsync(id);
            if (horarioAtencion == null)
            {
                return NotFound();
            }
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id", horarioAtencion.ProfesionalId);
            ViewBag.DiaSemana = ObtenerDiasSemana(horarioAtencion.Dia);
            return View(horarioAtencion);
        }

        // POST: HorarioAtencion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HorarioAtencion horarioAtencion)
        {
            if (id != horarioAtencion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(horarioAtencion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HorarioAtencionExists(horarioAtencion.Id))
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
            ViewData["ProfesionalId"] = new SelectList(_context.Users, "Id", "Id", horarioAtencion.ProfesionalId);
            ViewBag.DiaSemana = ObtenerDiasSemana(horarioAtencion.Dia);
            return View(horarioAtencion);
        }

        // GET: HorarioAtencion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horarioAtencion = await _context.HorariosAtencion
                .Include(h => h.Profesional)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (horarioAtencion == null)
            {
                return NotFound();
            }

            return View(horarioAtencion);
        }

        // POST: HorarioAtencion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var horarioAtencion = await _context.HorariosAtencion.FindAsync(id);
            if (horarioAtencion != null)
            {
                _context.HorariosAtencion.Remove(horarioAtencion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HorarioAtencionExists(int id)
        {
            return _context.HorariosAtencion.Any(e => e.Id == id);
        }

        private static SelectList ObtenerDiasSemana(DayOfWeek? diaSeleccionado = null)
        {
            var dias = new[]
            {
                new { Value = DayOfWeek.Monday, Text = "Lunes" },
                new { Value = DayOfWeek.Tuesday, Text = "Martes" },
                new { Value = DayOfWeek.Wednesday, Text = "Miércoles" },
                new { Value = DayOfWeek.Thursday, Text = "Jueves" },
                new { Value = DayOfWeek.Friday, Text = "Viernes" },
                new { Value = DayOfWeek.Saturday, Text = "Sábado" },
                new { Value = DayOfWeek.Sunday, Text = "Domingo" }
            };

            return new SelectList(dias, "Value", "Text", diaSeleccionado);
        }
    }
}
