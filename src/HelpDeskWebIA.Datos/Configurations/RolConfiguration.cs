using HelpDeskWebIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskWebIA.Datos.Configurations;

public sealed class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.Property(rol => rol.UrlId)
            .HasConversion(urlId => urlId.ToString(), valor => Ulid.Parse(valor))
            .HasColumnType("char(26)")
            .IsRequired();

        builder.HasIndex(rol => rol.UrlId)
            .IsUnique();
    }
}
