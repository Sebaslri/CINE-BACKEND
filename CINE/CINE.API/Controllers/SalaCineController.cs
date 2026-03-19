using CINE.APPLICATION.Commons.Bases.Request;
using CINE.APPLICATION.Dtos.Sala.Request;
using CINE.APPLICATION.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CINE.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaCineController : ControllerBase
    {
        private readonly ISalaCineApplication _salaApplication;

        public SalaCineController(ISalaCineApplication salaApplication)
        {
            _salaApplication = salaApplication;
        }

        [HttpGet]
        public async Task<IActionResult> ListSalas([FromQuery] BaseFiltersRequest filters)
        {
            var response = await _salaApplication.ListSalas(filters);
            return Ok(response);
        }

        [HttpGet("{salaId:int}")]
        public async Task<IActionResult> SalaById(int salaId)
        {
            var response = await _salaApplication.SalaById(salaId);
            return Ok(response);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterSala([FromBody] SalaRequestDto requestDto)
        {
            var response = await _salaApplication.RegisterSala(requestDto);
            return Ok(response);
        }

        [HttpPut("Edit/{salaId:int}")]
        public async Task<IActionResult> EditSala(int salaId, [FromBody] SalaRequestDto requestDto)
        {
            var response = await _salaApplication.EditSala(requestDto, salaId);
            return Ok(response);
        }

        [HttpPut("Remove/{salaId:int}")]
        public async Task<IActionResult> RemoveSala(int salaId)
        {
            var response = await _salaApplication.RemoveSala(salaId);
            return Ok(response);
        }

        [HttpGet("Indicators")]
        public async Task<IActionResult> GetIndicators()
        {
            var response = await _salaApplication.GetSalaIndicators();
            return Ok(response);
        }
    }
}