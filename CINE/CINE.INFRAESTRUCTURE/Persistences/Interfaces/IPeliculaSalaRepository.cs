using CINE.DOMAIN.Entities;
using System.Linq.Expressions;

namespace CINE.INFRAESTRUCTURE.Persistences.Interfaces
{
    public interface IPeliculaSalaRepository
    {
        IQueryable<PeliculaSalacine> GetPeliculasByFecha(DateTime fecha);

        IQueryable<PeliculaSalacine> GetEntityQuery(Expression<Func<PeliculaSalacine, bool>>? filter = null);
        Task<bool> RegisterAsync(PeliculaSalacine entity);

        Task<bool> AsignarPeliculasASala(int idSala, List<PeliculaSalacine> asignaciones);
        Task<List<PeliculaSalacine>> ObtenerPeliculasAsignadasPorSala(int idSala);

    }
}
