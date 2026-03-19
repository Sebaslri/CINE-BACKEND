using AutoMapper;
using CINE.APPLICATION.Commons.Bases.Request;
using CINE.APPLICATION.Commons.Bases.Response;
using CINE.APPLICATION.Commons.Ordering;
using CINE.APPLICATION.Dtos.Sala.Request;
using CINE.APPLICATION.Dtos.Sala.Response;
using CINE.APPLICATION.Interfaces;
using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using CINE.UTILITIES.Static;
using Microsoft.EntityFrameworkCore;

namespace CINE.APPLICATION.Services
{
    public class SalaCineApplication : ISalaCineApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderingQuery _ordering;
        private readonly IMapper _mapper;

        public SalaCineApplication(IUnitOfWork unitOfWork, IOrderingQuery ordering, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ordering = ordering;
            _mapper = mapper;
        }

        public async Task<BaseResponse<IEnumerable<SalaResponseDto>>> ListSalas(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<SalaResponseDto>>();
            try
            {
                var salas = _unitOfWork.SalaCine.GetAllQueryable();

                if (filters.NumFilter == 1 && !string.IsNullOrEmpty(filters.TextFilter))
                    salas = salas.Where(x => x.Nombre.Contains(filters.TextFilter));

                if (filters.StateFilter is not null)
                {
                    //Activa o Mantenimiento
                    salas = salas.Where(x => x.Estado!.Contains(filters.StateFilter));
                }

                filters.Sort ??= "Id";
                var items = await _ordering.Ordering(filters, salas, false).ToListAsync();
                response.IsSuccess = true;
                response.TotalRecords = await salas.CountAsync();
                response.Data = _mapper.Map<IEnumerable<SalaResponseDto>>(items);
                response.Message = ReplyMessage.MESSAGE_QUERY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<BaseResponse<SalaResponseDto>> SalaById(int salaId)
        {
            var response = new BaseResponse<SalaResponseDto>();
            try
            {
                var sala = await _unitOfWork.SalaCine.GetByIdAsync(salaId);
                if (sala == null)
                {
                    response.IsSuccess = false;
                    response.Message = ReplyMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }
                response.IsSuccess = true;
                response.Data = _mapper.Map<SalaResponseDto>(sala);
            }
            catch (Exception ex) { response.Message = ex.Message; }
            return response;
        }

        public async Task<BaseResponse<bool>> RegisterSala(SalaRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();
            try
            {
                var sala = _mapper.Map<SalaCine>(requestDto);
                response.Data = await _unitOfWork.SalaCine.RegisterAsync(sala);
                response.IsSuccess = true;
                response.Message = ReplyMessage.MESSAGE_SAVE;
            }
            catch (Exception ex) { response.Message = ex.Message; }
            return response;
        }

        public async Task<BaseResponse<bool>> EditSala(SalaRequestDto requestDto, int salaId)
        {
            var response = new BaseResponse<bool>();
            try
            {
                var sala = _mapper.Map<SalaCine>(requestDto);
                sala.Id = salaId;
                response.Data = await _unitOfWork.SalaCine.EditAsync(sala);
                response.IsSuccess = true;
                response.Message = ReplyMessage.MESSAGE_UPDATE;
            }
            catch (Exception ex) { response.Message = ex.Message; }
            return response;
        }

        public async Task<BaseResponse<bool>> RemoveSala(int salaId)
        {
            var response = new BaseResponse<bool>();
            try
            {
                response.Data = await _unitOfWork.SalaCine.RemoveAsync(salaId);
                response.IsSuccess = true;
                response.Message = ReplyMessage.MESSAGE_DELETE;
            }
            catch (Exception ex) { response.Message = ex.Message; }
            return response;
        }

        public async Task<BaseResponse<object>> GetSalaIndicators()
        {
            var response = new BaseResponse<object>();
            try
            {
                // 1. Totales básicos
                var totalSalas = await _unitOfWork.SalaCine.GetAllQueryable().CountAsync();
                var totalPeliculas = await _unitOfWork.Pelicula.GetAllQueryable().CountAsync();

                // 2. Cálculo de Salas Disponibles (< 3 películas)
                // Usamos la propiedad de navegación para que EF genere un sub-SELECT en SQL
                var totalSalasDisponibles = await _unitOfWork.SalaCine.GetAllQueryable()
                    .CountAsync(s => s.PeliculaSalacines.Count() < 3);

                response.IsSuccess = true;
                response.Data = new
                {
                    TotalSalas = totalSalas,
                    TotalPeliculas = totalPeliculas,
                    TotalSalasDisponibles = totalSalasDisponibles
                };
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
}