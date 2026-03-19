namespace CINE.DOMAIN.Entities;

public partial class SalaCine : BaseEntity
{

    public string Nombre { get; set; } = null!;

    public string? Estado { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<PeliculaSalacine> PeliculaSalacines { get; set; } = new List<PeliculaSalacine>();
}
