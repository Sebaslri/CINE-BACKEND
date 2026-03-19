using CINE.APPLICATION.Commons.Ordering;
using CINE.APPLICATION.Interfaces;
using CINE.APPLICATION.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;



namespace CINE.APPLICATION.Extensions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(configuration);

            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddTransient<IOrderingQuery, OrderingQuery>();
            services.AddTransient<IPeliculaApplication, PeliculaApplication>();
            services.AddTransient<ISalaCineApplication, SalaCineApplication>();
            services.AddTransient<IPeliculaSalaApplication, PeliculaSalaApplication>();


            return services;
        }

    }
}
