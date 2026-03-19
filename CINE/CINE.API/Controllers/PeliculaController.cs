using CINE.APPLICATION.Commons.Bases.Request;
using CINE.APPLICATION.Dtos.Pelicula.Request;
using CINE.APPLICATION.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CINE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculaController : ControllerBase
    {
        private readonly IPeliculaApplication _peliculaApplication;

        public PeliculaController(IPeliculaApplication peliculaApplication)
        {
            _peliculaApplication = peliculaApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListPeliculas([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _peliculaApplication.ListPeliculas(filters);
            return Ok(response);
        }

        [HttpGet("{peliculaId:int}")]
        public async Task<IActionResult> PeliculaById(int peliculaId)
        {
            var response = await _peliculaApplication.PeliculaById(peliculaId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterPelicula([FromBody] PeliculaRequestDto requestDto)
        {
            var response = await _peliculaApplication.RegisterPelicula(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{peliculaId:int}")]
        public async Task<IActionResult> EditPelicula(int peliculaId, [FromBody] PeliculaRequestDto requestDto)
        {
            var response = await _peliculaApplication.EditPelicula(requestDto, peliculaId);
            return Ok(response);
        }

        [HttpPut("Remove/{peliculaId:int}")]
        public async Task<IActionResult> RemovePelicula(int peliculaId)
        {
            var response = await _peliculaApplication.RemovePelicula(peliculaId);
            return Ok(response);
        }

        [HttpGet("GetSalaStatusByNombre/{nombreSala}")]
        public async Task<IActionResult> GetSalaStatusByNombre(string nombreSala)
        {
            var response = await _peliculaApplication.GetSalaStatusByNombre(nombreSala);
            return Ok(response);
        }

        [HttpGet("ListPeliculasByFechaPublicacion/{fecha}")]
        public async Task<IActionResult> ListPeliculasByFechaPublicacion(string fecha)
        {
            var response = await _peliculaApplication.ListPeliculasByFechaPublicacion(fecha);
            return Ok(response);
        }
    }
}
