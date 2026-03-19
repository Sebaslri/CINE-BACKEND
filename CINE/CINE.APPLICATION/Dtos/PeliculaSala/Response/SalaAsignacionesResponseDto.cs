namespace CINE.APPLICATION.Dtos.PeliculaSala.Response
{
    public class SalaAsignacionesResponseDto
    {
        public int IdSala { get; set; }
        public List<PeliculaAsignadaResponseDto> Peliculas { get; set; } = new();
    }
}
