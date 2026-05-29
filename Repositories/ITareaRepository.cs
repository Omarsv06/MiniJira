using MiniJira.Models;

namespace MiniJira.Repositories
{
    public interface ITareaRepository
    {
        Task CrearAsync(Tarea tarea);
        Task<Tarea?> ObtenerPorIdAsync(int id);
        Task ActualizarAsync(Tarea tarea);
        Task EliminarAsync(int id);
    }
}