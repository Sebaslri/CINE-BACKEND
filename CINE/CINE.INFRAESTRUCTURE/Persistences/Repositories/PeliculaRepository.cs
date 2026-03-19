using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CINE.INFRAESTRUCTURE.Persistences.Repositories
{
    public class PeliculaRepository : IPeliculaRepository
    {
        private readonly CineDbContext _context;

        public PeliculaRepository(CineDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pelicula>> GetAllAsync()
        {
            return await _context.Peliculas
                .Where(x => x.Activo == true)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Pelicula> GetByIdAsync(int id)
        {
            return await _context.Peliculas
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id.Equals(id) && x.Activo == true);
        }

        public async Task<bool> RegisterAsync(Pelicula pelicula)
        {
            pelicula.Activo = true;
            await _context.Peliculas.AddAsync(pelicula);
            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> EditAsync(Pelicula pelicula)
        {
            _context.Peliculas.Update(pelicula);
            _context.Entry(pelicula).Property(x => x.Activo).IsModified = false;
            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> RemoveAsync(int id)
        {
            var entidad = await _context.Peliculas.FirstOrDefaultAsync(x => x.Id == id);
            if (entidad == null) return false;

            entidad.Activo = false;

            
            var relaciones = _context.PeliculaSalacines.Where(x => x.IdSalaCine == id);
            _context.PeliculaSalacines.RemoveRange(relaciones);

            return await _context.SaveChangesAsync() > 0;
        }

        public IQueryable<Pelicula> GetEntityQuery(Expression<Func<Pelicula, bool>>? filter = null)
        {
            IQueryable<Pelicula> query = _context.Peliculas.AsNoTracking();

            if (filter != null)
                query = query.Where(filter);

            return query;
        }

        public IQueryable<Pelicula> GetAllQueryable()
        {
            var getAllQuery = GetEntityQuery(x => x.Activo == true);
            return getAllQuery;
        }

        public async Task<IEnumerable<Pelicula>> GetSelectAsync()
        {
            return await _context.Peliculas
                .Where(x => x.Activo == true)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}