using AutoMapper;
using CINE.APPLICATION.Dtos.Sala.Request;
using CINE.APPLICATION.Dtos.Sala.Response;
using CINE.DOMAIN.Entities;

namespace CINE.APPLICATION.Mappers
{
    public class SalaCineMappingsProfile : Profile
    {
        public SalaCineMappingsProfile()
        {
            CreateMap<SalaCine, SalaResponseDto>()
                .ForMember(x => x.SalaId, x => x.MapFrom(y => y.Id));

            CreateMap<SalaRequestDto, SalaCine>();
        }
    }
}