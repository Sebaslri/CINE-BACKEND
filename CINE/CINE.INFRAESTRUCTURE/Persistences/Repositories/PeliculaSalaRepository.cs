using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CINE.INFRAESTRUCTURE.Persistences.Repositories
{
    public  class PeliculaSalaRepository: IPeliculaSalaRepository
    {
        private readonly CineDbContext _context;
        public PeliculaSalaRepository(CineDbContext context)
        {
            _context = context;
        }

        public IQueryable<PeliculaSalacine> GetPeliculasByFecha(DateTime fecha)
        {
            return _context.PeliculaSalacines
                .Include(x => x.IdPeliculaNavigation)
                .Where(x => x.FechaPublicacion.Date == fecha.Date)
                .AsNoTracking();
        }

        public IQueryable<PeliculaSalacine> GetEntityQuery(Expression<Func<PeliculaSalacine, bool>>? filter = null)
        {
            IQueryable<PeliculaSalacine> query = _context.PeliculaSalacines.AsNoTracking();
            if (filter != null) query = query.Where(filter);
            return query;
        }

        public async Task<bool> RegisterAsync(PeliculaSalacine entity)
        {
            await _context.PeliculaSalacines.AddAsync(entity);
            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }

        public async Task<bool> AsignarPeliculasASala(int idSala, List<PeliculaSalacine> asignacionesNuevas)
        {
            // 1. Buscamos todas las asignaciones que existen actualmente para esa sala
            var asignacionesActuales = await _context.PeliculaSalacines
                .Where(x => x.IdSalaCine == idSala)
                .ToListAsync();

            // 2. ELIMINACIÓN: Borramos todo lo que había antes. 
            // Esto cubre el caso de "desmarcar" en los checkboxes.
            if (asignacionesActuales.Any())
            {
                _context.PeliculaSalacines.RemoveRange(asignacionesActuales);
            }

            // 3. ADICIÓN: Insertamos las nuevas que el usuario dejó marcadas
            if (asignacionesNuevas.Any())
            {
                await _context.PeliculaSalacines.AddRangeAsync(asignacionesNuevas);
            }

            // 4. Guardamos todo en una sola transacción
            var registrosAfectados = await _context.SaveChangesAsync();

            // Si la lista venía vacía (desmarcó todo), registrosAfectados será > 0 si borró algo
            return true;
        }

        public async Task<List<PeliculaSalacine>> ObtenerPeliculasAsignadasPorSala(int idSala)
        {
            return await _context.PeliculaSalacines
                .Include(x => x.IdPeliculaNavigation)
                .Where(x => x.IdSalaCine == idSala)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
