using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CINE.INFRAESTRUCTURE.Persistences.Repositories
{
    public class SalaCineRepository : ISalaCineRepository
    {
        private readonly CineDbContext _context;
        public SalaCineRepository(CineDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<SalaCine>> GetAllAsync()
        {
            return await _context.SalaCines
                .Where(x => x.Activo == true)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<SalaCine> GetByIdAsync(int id)
        {
            return await _context.SalaCines
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id.Equals(id) && x.Activo == true);
        }

        public async Task<bool> RegisterAsync(SalaCine entity)
        {
            entity.Activo = true;
            await _context.SalaCines.AddAsync(entity);
            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> EditAsync(SalaCine entity)
        {
            _context.SalaCines.Update(entity);
            _context.Entry(entity).Property(x => x.Activo).IsModified = false;
            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> RemoveAsync(int id)
        {
            var entidad = await _context.SalaCines.FirstOrDefaultAsync(x => x.Id == id);
            if (entidad == null) return false;

            entidad.Activo = false; 

            
            var relaciones = _context.PeliculaSalacines.Where(x => x.IdSalaCine == id);
            _context.PeliculaSalacines.RemoveRange(relaciones);

            return await _context.SaveChangesAsync() > 0;
        }

        public IQueryable<SalaCine> GetEntityQuery(Expression<Func<SalaCine, bool>>? filter = null)
        {
            IQueryable<SalaCine> query = _context.SalaCines.AsNoTracking();

            if (filter != null)
                query = query.Where(filter);

            return query;
        }

        public IQueryable<SalaCine> GetAllQueryable()
        {
            var getAllQuery = GetEntityQuery(x => x.Activo == true);
            return getAllQuery;
        }

        public async Task<IEnumerable<SalaCine>> GetSelectAsync()
        {
            return await _context.SalaCines
                .Where(x => x.Activo == true)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<SalaCine> GetSalaByName(string nombre)
        {
            return await _context.SalaCines
                .FirstOrDefaultAsync(x => x.Nombre.Contains(nombre) && x.Activo == true);
        }

        public async Task<int> CountPeliculasEnSala(int salaId)
        {
            return await _context.PeliculaSalacines
                .CountAsync(x => x.IdSalaCine == salaId);
        }
    }
}
