using MiniJira.Models;

namespace MiniJira.Repositories
{
    public interface IProyectoRepository
    {
        Task<List<Proyecto>> ObtenerTodosAsync();
        Task<Proyecto?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Proyecto proyecto);
        Task ActualizarAsync(Proyecto proyecto);
        Task EliminarAsync(int id);
    }
}