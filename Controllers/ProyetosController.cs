using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniJira.Models;
using MiniJira.Repositories;

namespace MiniJira.Controllers
{
    public class ProyectosController : Controller
    {
        private readonly IProyectoRepository _repository;

        public ProyectosController(IProyectoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var proyectos = await _repository.ObtenerTodosAsync();
            return View(proyectos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var proyecto = await _repository.ObtenerPorIdAsync(id);

            if (proyecto == null)
            {
                return NotFound();
            }

            return View(proyecto);
        }

        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Proyecto proyecto)
        {
            if (ModelState.IsValid)
            {
                await _repository.CrearAsync(proyecto);
                return RedirectToAction(nameof(Index));
            }

            return View(proyecto);
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var proyecto = await _repository.ObtenerPorIdAsync(id);

            if (proyecto == null)
            {
                return NotFound();
            }

            return View(proyecto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(Proyecto proyecto)
        {
            if (ModelState.IsValid)
            {
                await _repository.ActualizarAsync(proyecto);
                return RedirectToAction(nameof(Index));
            }

            return View(proyecto);
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var proyecto = await _repository.ObtenerPorIdAsync(id);

            if (proyecto == null)
            {
                return NotFound();
            }

            return View(proyecto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repository.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetProjectsJson()
        {
            var proyectos = await _repository.ObtenerTodosAsync();
            return Json(proyectos);
        }
    }
}