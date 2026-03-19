using CINE.DOMAIN.Entities;
using System.Linq.Expressions;

namespace CINE.INFRAESTRUCTURE.Persistences.Interfaces
{
    public interface ISalaCineRepository
    {
        Task<SalaCine> GetSalaByName(string nombre);
        Task<int> CountPeliculasEnSala(int salaId);


        Task<IEnumerable<SalaCine>> GetAllAsync();
        Task<SalaCine> GetByIdAsync(int id);
        Task<bool> RegisterAsync(SalaCine entity);
        Task<bool> EditAsync(SalaCine entity);
        Task<bool> RemoveAsync(int id);

        // Métodos para consultas avanzadas (Filtrado, Ordenación, Paginación)
        IQueryable<SalaCine> GetEntityQuery(Expression<Func<SalaCine, bool>>? filter = null);
        IQueryable<SalaCine> GetAllQueryable();
        Task<IEnumerable<SalaCine>> GetSelectAsync();


    }
}
