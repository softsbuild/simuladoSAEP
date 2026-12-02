using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClinicaOdonto.Models;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaOdonto.Controllers
{
    [Authorize]
    public class ProcedimetoOdontoController : Controller
    {
        private readonly DbClinicaContext _context;

        public ProcedimetoOdontoController(DbClinicaContext context)
        {
            _context = context;
        }

        // GET: ProcedimetoOdonto
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProcedimetoOdontos.ToListAsync());
        }

        // GET: ProcedimetoOdonto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var procedimetoOdonto = await _context.ProcedimetoOdontos
                .FirstOrDefaultAsync(m => m.Codigo == id);
            if (procedimetoOdonto == null)
            {
                return NotFound();
            }

            return View(procedimetoOdonto);
        }

        // GET: ProcedimetoOdonto/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProcedimetoOdonto/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,Nome,Tipo")] ProcedimetoOdonto procedimetoOdonto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(procedimetoOdonto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(procedimetoOdonto);
        }

        // GET: ProcedimetoOdonto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var procedimetoOdonto = await _context.ProcedimetoOdontos.FindAsync(id);
            if (procedimetoOdonto == null)
            {
                return NotFound();
            }
            return View(procedimetoOdonto);
        }

        // POST: ProcedimetoOdonto/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Codigo,Nome,Tipo")] ProcedimetoOdonto procedimetoOdonto)
        {
            if (id != procedimetoOdonto.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(procedimetoOdonto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProcedimetoOdontoExists(procedimetoOdonto.Codigo))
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
            return View(procedimetoOdonto);
        }

        // GET: ProcedimetoOdonto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var procedimetoOdonto = await _context.ProcedimetoOdontos
                .FirstOrDefaultAsync(m => m.Codigo == id);
            if (procedimetoOdonto == null)
            {
                return NotFound();
            }

            return View(procedimetoOdonto);
        }

        // POST: ProcedimetoOdonto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var procedimetoOdonto = await _context.ProcedimetoOdontos.FindAsync(id);
            if (procedimetoOdonto != null)
            {
                _context.ProcedimetoOdontos.Remove(procedimetoOdonto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProcedimetoOdontoExists(int id)
        {
            return _context.ProcedimetoOdontos.Any(e => e.Codigo == id);
        }
    }
}
