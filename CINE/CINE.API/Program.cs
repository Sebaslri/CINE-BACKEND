
using CINE.APPLICATION.Extensions;
using CINE.INFRAESTRUCTURE.Extensions;

namespace CINE.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;
            var Cors = "Cors";
            // Add services to the container.
            builder.Services.AddInjectionInfraestructure(configuration);
            builder.Services.AddInjectionApplication(configuration);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                //// Se crea una política CORS con el nombre "Cors"
                options.AddPolicy(name: Cors,
                    builder =>
                    {
                        builder.WithOrigins("*");// Permite que cualquier origen (frontend) acceda a la API
                        builder.AllowAnyMethod();// Permite todos los métodos HTTP
                        builder.AllowAnyHeader();// Permite cualquier header en la petición         
                    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.UseCors(Cors);
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
