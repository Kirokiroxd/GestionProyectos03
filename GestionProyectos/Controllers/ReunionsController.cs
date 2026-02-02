using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProyectos.Data;
using GestionProyectos.Models;

namespace GestionProyectos.Controllers
{
    public class ReunionsController : Controller
    {
        private readonly AppDbContext _context;

        public ReunionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reunions
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Reuniones.Include(r => r.Proyecto);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Reunions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reunion = await _context.Reuniones
                .Include(r => r.Proyecto)
                .FirstOrDefaultAsync(m => m.ReunionId == id);
            if (reunion == null)
            {
                return NotFound();
            }

            return View(reunion);
        }

        // GET: Reunions/Create
        public IActionResult Create()
        {
            ViewData["ProyectoId"] = new SelectList(_context.Proyectos, "ProyectoId", "Nombre");
            return View();
        }

        // POST: Reunions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReunionId,Tema,FechaHora,Lugar,ProyectoId")] Reunion reunion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reunion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProyectoId"] = new SelectList(_context.Proyectos, "ProyectoId", "Nombre", reunion.ProyectoId);
            return View(reunion);
        }

        // GET: Reunions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reunion = await _context.Reuniones.FindAsync(id);
            if (reunion == null)
            {
                return NotFound();
            }
            ViewData["ProyectoId"] = new SelectList(_context.Proyectos, "ProyectoId", "Nombre", reunion.ProyectoId);
            return View(reunion);
        }

        // POST: Reunions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReunionId,Tema,FechaHora,Lugar,ProyectoId")] Reunion reunion)
        {
            if (id != reunion.ReunionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reunion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReunionExists(reunion.ReunionId))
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
            ViewData["ProyectoId"] = new SelectList(_context.Proyectos, "ProyectoId", "Nombre", reunion.ProyectoId);
            return View(reunion);
        }

        // GET: Reunions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reunion = await _context.Reuniones
                .Include(r => r.Proyecto)
                .FirstOrDefaultAsync(m => m.ReunionId == id);
            if (reunion == null)
            {
                return NotFound();
            }

            return View(reunion);
        }

        // POST: Reunions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reunion = await _context.Reuniones.FindAsync(id);
            if (reunion != null)
            {
                _context.Reuniones.Remove(reunion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReunionExists(int id)
        {
            return _context.Reuniones.Any(e => e.ReunionId == id);
        }
    }
}
