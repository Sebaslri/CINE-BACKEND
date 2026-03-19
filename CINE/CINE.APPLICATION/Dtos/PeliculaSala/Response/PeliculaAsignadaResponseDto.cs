namespace CINE.APPLICATION.Dtos.PeliculaSala.Response
{
    public class PeliculaAsignadaResponseDto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
