using AutoMapper;
using CINE.APPLICATION.Commons.Bases.Response;
using CINE.APPLICATION.Dtos.PeliculaSala.Request;
using CINE.APPLICATION.Dtos.PeliculaSala.Response;
using CINE.APPLICATION.Interfaces;
using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using CINE.UTILITIES.Static;

public class PeliculaSalaApplication : IPeliculaSalaApplication
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;


    public PeliculaSalaApplication(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseResponse<bool>> AsignarPeliculas(AsignarPeliculasRequestDto requestDto)
    {
        var response = new BaseResponse<bool>();
        try
        {

            var asignaciones = new List<PeliculaSalacine>();

            if (requestDto.IdsPeliculas != null && requestDto.IdsPeliculas.Any())
            {
                asignaciones = requestDto.IdsPeliculas.Select(idPeli => new PeliculaSalacine
                {
                    IdSalaCine = requestDto.IdSala,
                    IdPelicula = idPeli,
                    FechaPublicacion = requestDto.FechaInicio,
                    FechaFin = requestDto.FechaFin
                }).ToList();
            }

            response.Data = await _unitOfWork.PeliculaSala.AsignarPeliculasASala(requestDto.IdSala, asignaciones);

            response.IsSuccess = true;
            response.Message = ReplyMessage.MESSAGE_SAVE;
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }
        return response;
    }

    public async Task<BaseResponse<SalaAsignacionesResponseDto>> ObtenerAsignaciones(int idSala)
    {
        var response = new BaseResponse<SalaAsignacionesResponseDto>();
        try
        {
            var entidades = await _unitOfWork.PeliculaSala.ObtenerPeliculasAsignadasPorSala(idSala);

            response.Data = new SalaAsignacionesResponseDto
            {
                IdSala = idSala,
                Peliculas = _mapper.Map<List<PeliculaAsignadaResponseDto>>(entidades)
            };

            response.IsSuccess = true;
            response.Message = ReplyMessage.MESSAGE_QUERY;
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }
        return response;
    }
}