using CINE.APPLICATION.Commons.Bases.Request;
using CINE.APPLICATION.Commons.Bases.Response;
using CINE.APPLICATION.Dtos.Sala.Request;
using CINE.APPLICATION.Dtos.Sala.Response;

namespace CINE.APPLICATION.Interfaces
{
    public interface ISalaCineApplication
    {
        Task<BaseResponse<IEnumerable<SalaResponseDto>>> ListSalas(BaseFiltersRequest filters);
        Task<BaseResponse<SalaResponseDto>> SalaById(int salaId);
        Task<BaseResponse<bool>> RegisterSala(SalaRequestDto requestDto);
        Task<BaseResponse<bool>> EditSala(SalaRequestDto requestDto, int salaId);
        Task<BaseResponse<bool>> RemoveSala(int salaId);
        Task<BaseResponse<object>> GetSalaIndicators();
    }
}
