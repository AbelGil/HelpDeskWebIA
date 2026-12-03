using HelpDeskWebIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskWebIA.Datos.Configurations;

public sealed class UsuarioPermisoConfiguration : IEntityTypeConfiguration<UsuarioPermiso>
{
    public void Configure(EntityTypeBuilder<UsuarioPermiso> builder)
    {
        builder.HasKey(usuarioPermiso => new { usuarioPermiso.UsuarioId, usuarioPermiso.PermisoId });
        builder.HasOne(usuarioPermiso => usuarioPermiso.Usuario)
            .WithMany()
            .HasForeignKey(usuarioPermiso => usuarioPermiso.UsuarioId);
        builder.HasOne(usuarioPermiso => usuarioPermiso.Permiso)
            .WithMany()
            .HasForeignKey(usuarioPermiso => usuarioPermiso.PermisoId);
        builder.HasIndex(usuarioPermiso => usuarioPermiso.PermisoId);
    }
}
