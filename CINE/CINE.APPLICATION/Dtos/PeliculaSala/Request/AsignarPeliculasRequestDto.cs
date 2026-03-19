namespace CINE.APPLICATION.Dtos.PeliculaSala.Request
{
    public class AsignarPeliculasRequestDto
    {
        public int IdSala { get; set; }
        public List<int> IdsPeliculas { get; set; } = new();
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
