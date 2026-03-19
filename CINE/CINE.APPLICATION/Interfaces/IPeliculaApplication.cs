using CINE.APPLICATION.Commons.Bases.Request;
using CINE.APPLICATION.Commons.Bases.Response;
using CINE.APPLICATION.Commons.Select;
using CINE.APPLICATION.Dtos.Pelicula.Request;
using CINE.APPLICATION.Dtos.Pelicula.Response;
using CINE.APPLICATION.Dtos.Sala.Response;

namespace CINE.APPLICATION.Interfaces
{
    public interface IPeliculaApplication
    {
        Task<BaseResponse<IEnumerable<PeliculaResponseDto>>> ListPeliculas(BaseFiltersRequest filters);
        //Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectPeliculas();
        Task<BaseResponse<PeliculaResponseDto>> PeliculaById(int peliculaId);
        Task<BaseResponse<bool>> RegisterPelicula(PeliculaRequestDto requestDto);
        Task<BaseResponse<bool>> EditPelicula(PeliculaRequestDto requestDto, int peliculaId);
        Task<BaseResponse<bool>> RemovePelicula(int peliculaId);



        Task<BaseResponse<IEnumerable<PeliculaResponseDto>>> ListPeliculasByFechaPublicacion(string fecha);
        Task<BaseResponse<SalaStatusResponseDto>> GetSalaStatusByNombre(string nombreSala);
    }
}
