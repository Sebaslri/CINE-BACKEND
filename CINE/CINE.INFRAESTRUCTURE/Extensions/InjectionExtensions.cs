using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using CINE.INFRAESTRUCTURE.Persistences.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CINE.INFRAESTRUCTURE.Extensions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionInfraestructure(this IServiceCollection service, IConfiguration configuration)
        {
            var Assembly = typeof(CineDbContext).Assembly.FullName;

            service.AddDbContext<CineDbContext>(
                option => option.UseSqlServer(configuration.GetConnectionString("CINEConnection"), b => b.MigrationsAssembly(Assembly)),
                ServiceLifetime.Transient
                );

            service.AddScoped<IUnitOfWork, UnitOfWork>();

            return service;
        }
    }
}
