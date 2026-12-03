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
        builder.Property(usuario => usuario.Email)
            .IsRequired();
        builder.Property(usuario => usuario.NormalizedEmail)
            .IsRequired();

        builder.HasIndex(usuario => usuario.UrlId)
            .IsUnique();
        builder.HasIndex(usuario => usuario.NormalizedEmail)
            .IsUnique()
            .HasDatabaseName("EmailIndex");
    }
}
