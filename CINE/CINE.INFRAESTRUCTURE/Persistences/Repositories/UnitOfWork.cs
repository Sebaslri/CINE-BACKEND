using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace CINE.INFRAESTRUCTURE.Persistences.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CineDbContext _context;
        public IPeliculaRepository Pelicula { get; private set; }
        public ISalaCineRepository SalaCine { get; private set; }
        public IPeliculaSalaRepository PeliculaSala { get; private set; }

        public UnitOfWork(CineDbContext context)
        {
            _context = context;
            Pelicula = new PeliculaRepository(_context);
            SalaCine = new SalaCineRepository(_context);
            PeliculaSala = new PeliculaSalaRepository(_context);
        }

        public IDbTransaction BeginTransaction()
        {
            var transaction = _context.Database.BeginTransaction();
            return transaction.GetDbTransaction();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
