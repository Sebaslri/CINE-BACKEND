using CINE.APPLICATION.Dtos.PeliculaSala.Request;
using CINE.APPLICATION.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CINE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculaSalaController : ControllerBase
    {
        private readonly IPeliculaSalaApplication _peliculaSalaApp;

        public PeliculaSalaController(IPeliculaSalaApplication peliculaSalaApp)
        {
            _peliculaSalaApp = peliculaSalaApp;
        }

        [HttpPost("Asignar")]
        public async Task<IActionResult> Asignar([FromBody] AsignarPeliculasRequestDto requestDto)
        {
            var response = await _peliculaSalaApp.AsignarPeliculas(requestDto);
            return Ok(response);
        }

        [HttpGet("ObtenerAsignaciones/{idSala:int}")]
        public async Task<IActionResult> ObtenerAsignaciones(int idSala)
        {
            var response = await _peliculaSalaApp.ObtenerAsignaciones(idSala);
            return Ok(response);
        }
    }
}