using AutoMapper;
using CINE.APPLICATION.Commons.Bases.Request;
using CINE.APPLICATION.Commons.Bases.Response;
using CINE.APPLICATION.Commons.Ordering;
using CINE.APPLICATION.Dtos.Pelicula.Request;
using CINE.APPLICATION.Dtos.Pelicula.Response;
using CINE.APPLICATION.Dtos.Sala.Response;
using CINE.APPLICATION.Interfaces;
using CINE.DOMAIN.Entities;
using CINE.INFRAESTRUCTURE.Persistences.Interfaces;
using CINE.UTILITIES.Static;
using Microsoft.EntityFrameworkCore;

namespace CINE.APPLICATION.Services
{
    public class PeliculaApplication : IPeliculaApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderingQuery _ordering;
        private readonly IMapper _mapper;

        public PeliculaApplication(IUnitOfWork unitOfWork, IOrderingQuery ordering, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ordering = ordering;
            _mapper = mapper;
        }


        public async Task<BaseResponse<IEnumerable<PeliculaResponseDto>>> ListPeliculas(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<PeliculaResponseDto>>();

            try
            {
                var peliculas = _unitOfWork.Pelicula.GetAllQueryable()
                    .AsQueryable();

                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            peliculas = peliculas.Where(x => x.Nombre!.Contains(filters.TextFilter));
                            break;
                    }
                }


                filters.Sort ??= "Id";

                var items = await _ordering.Ordering(filters, peliculas, false).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await peliculas.CountAsync();
                response.Data = _mapper.Map<IEnumerable<PeliculaResponseDto>>(items);
                response.Message = ReplyMessage.MESSAGE_QUERY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ReplyMessage.MESSAGE_EXCEPTION;
                response.Message = ex.Message;  
            }

            return response;
        }


        public async Task<BaseResponse<PeliculaResponseDto>> PeliculaById(int peliculaId)
        {
            var response = new BaseResponse<PeliculaResponseDto>();
            try
            {
                var pelicula = await _unitOfWork.Pelicula.GetByIdAsync(peliculaId);

                if (pelicula is null)
                {
                    response.IsSuccess = false;
                    response.Message = ReplyMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.IsSuccess = true;
                response.TotalRecords = 1;
                response.Data = _mapper.Map<PeliculaResponseDto>(pelicula);
                response.Message = ReplyMessage.MESSAGE_QUERY;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ReplyMessage.MESSAGE_EXCEPTION;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterPelicula(PeliculaRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();
            try
            {
                var pelicula = _mapper.Map<Pelicula>(requestDto);
                response.Data = await _unitOfWork.Pelicula.RegisterAsync(pelicula);
                response.IsSuccess = true;
                response.Message = ReplyMessage.MESSAGE_SAVE;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ReplyMessage.MESSAGE_EXCEPTION;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<BaseResponse<bool>> EditPelicula(PeliculaRequestDto requestDto, int peliculaId)
        {
            var response = new BaseResponse<bool>();
            try
            {
                var peliculaById = await PeliculaById(peliculaId);

                if (peliculaById.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ReplyMessage.MESSAGE_FAILED;
                    return response;
                }

                var pelicula = _mapper.Map<Pelicula>(requestDto);
                pelicula.Id = peliculaId;
                response.Data = await _unitOfWork.Pelicula.EditAsync(pelicula);
                response.IsSuccess = true;
                response.Message = ReplyMessage.MESSAGE_UPDATE;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ReplyMessage.MESSAGE_EXCEPTION;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RemovePelicula(int peliculaId)
        {
            var response = new BaseResponse<bool>();
            try
            {
                var peliculaById = await PeliculaById(peliculaId);

                if (peliculaById.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ReplyMessage.MESSAGE_FAILED;
                    return response;
                }

                response.Data = await _unitOfWork.Pelicula.RemoveAsync(peliculaId);
                response.IsSuccess = true;
                response.Message = ReplyMessage.MESSAGE_DELETE;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ReplyMessage.MESSAGE_EXCEPTION;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<BaseResponse<IEnumerable<PeliculaResponseDto>>> ListPeliculasByFechaPublicacion(string fechaStr)
        {
            var response = new BaseResponse<IEnumerable<PeliculaResponseDto>>();

            if (!DateTime.TryParse(fechaStr, out DateTime fechaValida))
            {
                response.IsSuccess = false;
                response.Message = ReplyMessage.MESSAGE_DATE_INVALID;
                return response;
            }

            try
            {
                var query = _unitOfWork.PeliculaSala.GetPeliculasByFecha(fechaValida);
                var peliEntidades = await query.Select(x => x.IdPeliculaNavigation).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = peliEntidades.Count();
                response.Data = _mapper.Map<IEnumerable<PeliculaResponseDto>>(peliEntidades);
                response.Message = ReplyMessage.MESSAGE_QUERY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<BaseResponse<SalaStatusResponseDto>> GetSalaStatusByNombre(string nombreSala)
        {
            var response = new BaseResponse<SalaStatusResponseDto>();
            try
            {
                var sala = await _unitOfWork.SalaCine.GetSalaByName(nombreSala);
                if (sala is null)
                {
                    response.IsSuccess = false;
                    response.Message = ReplyMessage.MESSAGE_HALL_EMPTY;
                    return response;
                }

                int count = await _unitOfWork.SalaCine.CountPeliculasEnSala(sala.Id);
                string mensaje = "";

                if (count < 3)
                    mensaje = "Sala disponible";
                else if (count >= 3 && count <= 5)
                    mensaje = $"Sala con {count} películas asignadas";
                else
                    mensaje = "Sala no disponible";

                response.IsSuccess = true;
                response.Data = new SalaStatusResponseDto
                {
                    NombreSala = sala.Nombre,
                    CantidadPeliculas = count,
                    Mensaje = mensaje
                };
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
