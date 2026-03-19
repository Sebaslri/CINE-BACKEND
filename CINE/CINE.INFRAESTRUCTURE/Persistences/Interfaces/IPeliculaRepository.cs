// CINE.INFRAESTRUCTURE.Persistences.Interfaces/IPeliculaRepository.cs
using CINE.DOMAIN.Entities;
using System.Linq.Expressions;

namespace CINE.INFRAESTRUCTURE.Persistences.Interfaces
{
    public interface IPeliculaRepository
    {
        Task<IEnumerable<Pelicula>> GetAllAsync();
        Task<Pelicula> GetByIdAsync(int id);
        Task<bool> RegisterAsync(Pelicula pelicula);
        Task<bool> EditAsync(Pelicula pelicula);
        Task<bool> RemoveAsync(int id);

        // Métodos para consultas avanzadas (Filtrado, Ordenación, Paginación)
        IQueryable<Pelicula> GetEntityQuery(Expression<Func<Pelicula, bool>>? filter = null);
        IQueryable<Pelicula> GetAllQueryable();
        Task<IEnumerable<Pelicula>> GetSelectAsync();
    }
}