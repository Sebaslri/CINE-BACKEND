using CINE.APPLICATION.Commons.Bases.Response;
using CINE.APPLICATION.Dtos.PeliculaSala.Request;
using CINE.APPLICATION.Dtos.PeliculaSala.Response;

namespace CINE.APPLICATION.Interfaces
{
    public interface IPeliculaSalaApplication
    {
        Task<BaseResponse<bool>> AsignarPeliculas(AsignarPeliculasRequestDto requestDto);
        Task<BaseResponse<SalaAsignacionesResponseDto>> ObtenerAsignaciones(int idSala);
    }
}
