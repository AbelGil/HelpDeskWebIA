using HelpDeskWebIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskWebIA.Datos.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(usuario => usuario.UrlId)
            .HasConversion(urlId => urlId.ToString(), valor => Ulid.Parse(valor))
            .HasColumnType("char(26)")
            .IsRequired();

        builder.HasIndex(usuario => usuario.UrlId)
            .IsUnique();
    }
}
