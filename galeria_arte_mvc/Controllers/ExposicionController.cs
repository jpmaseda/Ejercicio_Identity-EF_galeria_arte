using galeria_arte_mvc.Data;
using galeria_arte_mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Threading.Tasks;

namespace galeria_arte_mvc.Controllers
{
    [Authorize]

    public class ExposicionController : Controller
    {
        private readonly GaleriaDbContext _context;

        public ExposicionController(GaleriaDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = Roles.Admin)]

        // GET: Exposicion
        public async Task<IActionResult> Index()
        {
            return View(await _context.Exposiciones.ToListAsync());
        }

        [Authorize]
        // GET: Exposicion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exposicion = await _context.Exposiciones
                .Include(x => x.ObrasExpuestas)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exposicion == null)
            {
                return NotFound();
            }

            return View(exposicion);
        }
        [Authorize(Roles = Roles.Admin)]

        // GET: Exposicion/Create
        public IActionResult Create()
        {
            return View();
        }
        [Authorize(Roles = Roles.Admin)]

        // POST: Exposicion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,FechaInicio,FechaFin")] Exposicion exposicion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exposicion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exposicion);
        }
        [Authorize(Roles = Roles.Admin)]

        // GET: Exposicion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exposicion = await _context.Exposiciones.FindAsync(id);
            if (exposicion == null)
            {
                return NotFound();
            }
            return View(exposicion);
        }
        [Authorize(Roles = Roles.Admin)]

        // POST: Exposicion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,FechaInicio,FechaFin")] Exposicion exposicion)
        {
            if (id != exposicion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exposicion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExposicionExists(exposicion.Id))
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
            return View(exposicion);
        }
        [Authorize(Roles = Roles.Admin)]

        // GET: Exposicion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exposicion = await _context.Exposiciones
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exposicion == null)
            {
                return NotFound();
            }

            return View(exposicion);
        }
        [Authorize(Roles = Roles.Admin)]

        // POST: Exposicion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exposicion = await _context.Exposiciones.FindAsync(id);
            if (exposicion != null)
            {
                _context.Exposiciones.Remove(exposicion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = Roles.Admin)]

        private bool ExposicionExists(int id)
        {
            return _context.Exposiciones.Any(e => e.Id == id);
        }
        [Authorize(Roles = Roles.Admin)]

        [HttpGet]
        public async Task<IActionResult> SeleccionObras(int id)
        {
            ViewBag.idExpo = id;
            var obras = await _context.Obras
                .Where(o => !o.ExposicionesObras.Any(e => e.Id == id))
                .Include(o => o.Artista)
                .ToListAsync();
            return View(obras);
        }
        [Authorize(Roles = Roles.Admin)]

        [HttpPost]
        public async Task<IActionResult> SeleccionObras(int expoId, List<Guid> obraIds)
        {
            var expo = _context.Exposiciones
                .Include(e => e.ObrasExpuestas)
                .FirstOrDefault(i => i.Id == expoId);

            if (expo == null)
                return NotFound();

            foreach (var id in obraIds)
            {
                var obra = new Obra { Id = id };
                _context.Attach(obra);
                if (expo.ObrasExpuestas == null)
                    expo.ObrasExpuestas = new List<Obra>();
                expo.ObrasExpuestas.Add(obra);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = expoId });
        }
        [Authorize(Roles = Roles.Admin)]

        public async Task<IActionResult> DeleteObraExpo(int idExpo, Guid idObra)
        {
            var expo = await _context.Exposiciones
                .Where(i => i.Id == idExpo)
                .Include(o => o.ObrasExpuestas)
                .FirstOrDefaultAsync();

            if (expo == null || expo.ObrasExpuestas == null) return NotFound();

            var obra = expo.ObrasExpuestas.FirstOrDefault(o => o.Id == idObra);
            expo.ObrasExpuestas.Remove(obra);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = idExpo });
        }
    }
}
