using AutoMapper;
using CINE.APPLICATION.Dtos.Pelicula.Request;
using CINE.APPLICATION.Dtos.Pelicula.Response;
using CINE.DOMAIN.Entities;

namespace CINE.APPLICATION.Mappers
{
    public class PeliculaMappingsProfile : Profile
    {
        public PeliculaMappingsProfile()
        {
            CreateMap<Pelicula, PeliculaResponseDto>()
                .ForMember(x => x.PeliculaId, x => x.MapFrom(y => y.Id));

            CreateMap<PeliculaRequestDto, Pelicula>();


        }
    }
}
