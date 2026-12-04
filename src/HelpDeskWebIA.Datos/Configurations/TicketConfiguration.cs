using HelpDeskWebIA.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpDeskWebIA.Datos.Configurations;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(ticket => ticket.Id);
        builder.Property(ticket => ticket.Id)
            .ValueGeneratedOnAdd();
        builder.Property(ticket => ticket.UrlId)
            .HasConversion(urlId => urlId.ToString(), valor => Ulid.Parse(valor))
            .HasColumnType("char(26)")
            .IsRequired();
        builder.Property(ticket => ticket.Asunto)
            .HasMaxLength(150)
            .IsRequired();
        builder.Property(ticket => ticket.Descripcion)
            .HasMaxLength(4000)
            .IsRequired();
        builder.Property(ticket => ticket.Estado)
            .IsRequired();

        builder.HasIndex(ticket => ticket.UrlId)
            .IsUnique();

        builder.HasOne(ticket => ticket.Solicitante)
            .WithMany()
            .HasForeignKey(ticket => ticket.SolicitanteId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
