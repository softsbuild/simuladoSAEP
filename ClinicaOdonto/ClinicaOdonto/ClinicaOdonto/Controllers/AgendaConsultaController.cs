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
    public class AgendaConsultaController : Controller
    {
        private readonly DbClinicaContext _context;

        public AgendaConsultaController(DbClinicaContext context)
        {
            _context = context;
        }

        // GET: AgendaConsulta
        public async Task<IActionResult> Index()
        {
            var dbClinicaContext = _context.AgendaConsulta.Include(a => a.CodigoPacienteNavigation).Include(a => a.CodigoProcedimentoNavigation);
            return View(await dbClinicaContext.ToListAsync());
        }

        // GET: AgendaConsulta/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendaConsulta = await _context.AgendaConsulta
                .Include(a => a.CodigoPacienteNavigation)
                .Include(a => a.CodigoProcedimentoNavigation)
                .FirstOrDefaultAsync(m => m.Codigo == id);
            if (agendaConsulta == null)
            {
                return NotFound();
            }

            return View(agendaConsulta);
        }

        // GET: AgendaConsulta/Create
        public IActionResult Create()
        {
            ViewData["CodigoPaciente"] = new SelectList(_context.Pacientes, "Codigo", "Codigo");
            ViewData["CodigoProcedimento"] = new SelectList(_context.ProcedimetoOdontos, "Codigo", "Codigo");
            return View();
        }

        // POST: AgendaConsulta/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,Status,Descricao,DataConsulta,CodigoProcedimento,CodigoPaciente")] AgendaConsulta agendaConsulta)
        {
            if (ModelState.IsValid)
            {
                _context.Add(agendaConsulta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CodigoPaciente"] = new SelectList(_context.Pacientes, "Codigo", "Codigo", agendaConsulta.CodigoPaciente);
            ViewData["CodigoProcedimento"] = new SelectList(_context.ProcedimetoOdontos, "Codigo", "Codigo", agendaConsulta.CodigoProcedimento);
            return View(agendaConsulta);
        }

        // GET: AgendaConsulta/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendaConsulta = await _context.AgendaConsulta.FindAsync(id);
            if (agendaConsulta == null)
            {
                return NotFound();
            }
            ViewData["CodigoPaciente"] = new SelectList(_context.Pacientes, "Codigo", "Codigo", agendaConsulta.CodigoPaciente);
            ViewData["CodigoProcedimento"] = new SelectList(_context.ProcedimetoOdontos, "Codigo", "Codigo", agendaConsulta.CodigoProcedimento);
            return View(agendaConsulta);
        }

        // POST: AgendaConsulta/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Codigo,Status,Descricao,DataConsulta,CodigoProcedimento,CodigoPaciente")] AgendaConsulta agendaConsulta)
        {
            if (id != agendaConsulta.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(agendaConsulta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgendaConsultaExists(agendaConsulta.Codigo))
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
            ViewData["CodigoPaciente"] = new SelectList(_context.Pacientes, "Codigo", "Codigo", agendaConsulta.CodigoPaciente);
            ViewData["CodigoProcedimento"] = new SelectList(_context.ProcedimetoOdontos, "Codigo", "Codigo", agendaConsulta.CodigoProcedimento);
            return View(agendaConsulta);
        }

        // GET: AgendaConsulta/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendaConsulta = await _context.AgendaConsulta
                .Include(a => a.CodigoPacienteNavigation)
                .Include(a => a.CodigoProcedimentoNavigation)
                .FirstOrDefaultAsync(m => m.Codigo == id);
            if (agendaConsulta == null)
            {
                return NotFound();
            }

            return View(agendaConsulta);
        }

        // POST: AgendaConsulta/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agendaConsulta = await _context.AgendaConsulta.FindAsync(id);
            if (agendaConsulta != null)
            {
                _context.AgendaConsulta.Remove(agendaConsulta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AgendaConsultaExists(int id)
        {
            return _context.AgendaConsulta.Any(e => e.Codigo == id);
        }
    }
}
