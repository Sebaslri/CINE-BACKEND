using AutoMapper;
using CINE.APPLICATION.Dtos.PeliculaSala.Response;
using CINE.DOMAIN.Entities;

namespace CINE.APPLICATION.Mappers
{
    public class PeliculaSalaMappingsProfile : Profile
    {
        public PeliculaSalaMappingsProfile()
        {
            CreateMap<PeliculaSalacine, PeliculaAsignadaResponseDto>()
            .ForMember(x => x.Id, x => x.MapFrom(y => y.IdPelicula))
            .ForMember(x => x.Nombre, x => x.MapFrom(y => y.IdPeliculaNavigation.Nombre))
            .ForMember(x => x.FechaPublicacion, x => x.MapFrom(y => y.FechaPublicacion))
            .ForMember(x => x.FechaFin, x => x.MapFrom(y => y.FechaFin));

        }
    }
}