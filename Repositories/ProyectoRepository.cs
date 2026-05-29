using Microsoft.EntityFrameworkCore;
using MiniJira.Data;
using MiniJira.Models;

namespace MiniJira.Repositories
{
    public class ProyectoRepository : IProyectoRepository
    {
        private readonly AppDbContext _context;

        public ProyectoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Proyecto>> ObtenerTodosAsync()
        {
            return await _context.Proyectos
                .Include(p => p.Tareas)
                .ToListAsync();
        }

        public async Task<Proyecto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Proyectos
                .Include(p => p.Tareas)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CrearAsync(Proyecto proyecto)
        {
            await _context.Proyectos.AddAsync(proyecto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Proyecto proyecto)
        {
            _context.Proyectos.Update(proyecto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var proyecto = await _context.Proyectos.FindAsync(id);

            if (proyecto != null)
            {
                _context.Proyectos.Remove(proyecto);
                await _context.SaveChangesAsync();
            }
        }
    }
}