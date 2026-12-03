using HelpDeskWebIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskWebIA.Datos.Configurations;

public sealed class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    private const int LongitudNombre = 150;
    private const int LongitudDescripcion = 500;
    private const int LongitudModulo = 100;

    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.Property(permiso => permiso.Nombre)
            .HasMaxLength(LongitudNombre)
            .IsRequired();
        builder.Property(permiso => permiso.Descripcion)
            .HasMaxLength(LongitudDescripcion)
            .IsRequired();
        builder.Property(permiso => permiso.Modulo)
            .HasMaxLength(LongitudModulo)
            .IsRequired();
        builder.HasIndex(permiso => permiso.Nombre)
            .IsUnique()
            .HasFilter("[EstaEliminado] = 0");
    }
}
