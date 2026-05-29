using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniJira.Models;
using MiniJira.Repositories;

namespace MiniJira.Controllers
{
    [Authorize]
    public class TareasController : Controller
    {
        private readonly ITareaRepository _tareaRepository;

        public TareasController(ITareaRepository tareaRepository)
        {
            _tareaRepository = tareaRepository;
        }

        public IActionResult Create(int proyectoId)
        {
            var tarea = new Tarea
            {
                ProyectoId = proyectoId
            };

            return View(tarea);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Tarea tarea)
        {
            if (ModelState.IsValid)
            {
                await _tareaRepository.CrearAsync(tarea);
                return RedirectToAction("Details", "Proyectos", new { id = tarea.ProyectoId });
            }

            return View(tarea);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tarea = await _tareaRepository.ObtenerPorIdAsync(id);

            if (tarea == null)
            {
                return NotFound();
            }

            return View(tarea);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Tarea tarea)
        {
            if (ModelState.IsValid)
            {
                await _tareaRepository.ActualizarAsync(tarea);
                return RedirectToAction("Details", "Proyectos", new { id = tarea.ProyectoId });
            }

            return View(tarea);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var tarea = await _tareaRepository.ObtenerPorIdAsync(id);

            if (tarea == null)
            {
                return NotFound();
            }

            return View(tarea);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, int proyectoId)
        {
            await _tareaRepository.EliminarAsync(id);
            return RedirectToAction("Details", "Proyectos", new { id = proyectoId });
        }
    }
}