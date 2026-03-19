using CINE.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CINE.INFRAESTRUCTURE.Persistences.Contexts.Configurations
{
    public class PeliculaSalacineConfiguration : IEntityTypeConfiguration<PeliculaSalacine>
    {
        public void Configure(EntityTypeBuilder<PeliculaSalacine> builder)
        {

            builder.HasKey(e => e.Id);

            builder.ToTable("pelicula_salacine");

            builder.Property(e => e.Id).HasColumnName("id_pelicula_sala");
            builder.Property(e => e.FechaFin)
                .HasColumnType("datetime")
                .HasColumnName("fecha_fin");
            builder.Property(e => e.FechaPublicacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_publicacion");
            builder.Property(e => e.IdPelicula).HasColumnName("id_pelicula");
            builder.Property(e => e.IdSalaCine).HasColumnName("id_sala_cine");

            builder.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.PeliculaSalacines)
                .HasForeignKey(d => d.IdPelicula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pelicula");

            builder.HasOne(d => d.IdSalaCineNavigation).WithMany(p => p.PeliculaSalacines)
                .HasForeignKey(d => d.IdSalaCine)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sala");
        }
    }
}
