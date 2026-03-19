namespace CINE.DOMAIN.Entities;

public partial class Pelicula : BaseEntity
{
    public string Nombre { get; set; } = null!;

    public int Duracion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<PeliculaSalacine> PeliculaSalacines { get; set; } = new List<PeliculaSalacine>();
}
