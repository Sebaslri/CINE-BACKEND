using System.Data;

namespace CINE.INFRAESTRUCTURE.Persistences.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IPeliculaRepository Pelicula { get; }
        ISalaCineRepository SalaCine { get; }
        IPeliculaSalaRepository PeliculaSala { get; }

        void SaveChanges();
        Task SaveChangesAsync();
        IDbTransaction BeginTransaction();
    }
}
