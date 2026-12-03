using HelpDeskWebIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskWebIA.Datos.Configurations;

public sealed class RolPermisoConfiguration : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> builder)
    {
        builder.HasKey(rolPermiso => new { rolPermiso.RolId, rolPermiso.PermisoId });
        builder.HasOne(rolPermiso => rolPermiso.Rol)
            .WithMany()
            .HasForeignKey(rolPermiso => rolPermiso.RolId);
        builder.HasOne(rolPermiso => rolPermiso.Permiso)
            .WithMany()
            .HasForeignKey(rolPermiso => rolPermiso.PermisoId);
        builder.HasIndex(rolPermiso => rolPermiso.PermisoId);
    }
}
