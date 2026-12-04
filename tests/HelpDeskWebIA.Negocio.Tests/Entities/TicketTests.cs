using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Common;
using HelpDeskWebIA.Entidades.Enums;

namespace HelpDeskWebIA.Negocio.Tests.Entities;

public sealed class TicketTests
{
    [Fact]
    public void Ticket_DerivaDeEntidadAuditableYContieneCamposDeNegocio()
    {
        Ticket ticket = new();

        Assert.IsAssignableFrom<EntidadAuditable>(ticket);
        Assert.Equal(typeof(int), typeof(Ticket).GetProperty(nameof(Ticket.Id))!.PropertyType);
        Assert.Equal(typeof(Ulid), typeof(Ticket).GetProperty(nameof(Ticket.UrlId))!.PropertyType);
        Assert.Equal(typeof(string), typeof(Ticket).GetProperty(nameof(Ticket.Asunto))!.PropertyType);
        Assert.Equal(typeof(string), typeof(Ticket).GetProperty(nameof(Ticket.Descripcion))!.PropertyType);
        Assert.Equal(typeof(int), typeof(Ticket).GetProperty(nameof(Ticket.SolicitanteId))!.PropertyType);
        Assert.Equal(typeof(Usuario), typeof(Ticket).GetProperty(nameof(Ticket.Solicitante))!.PropertyType);
        Assert.Equal(EstadoTicket.Abierto, ticket.Estado);
    }

    [Fact]
    public void EstadoTicket_ContieneLosCuatroEstadosAcordados()
    {
        Assert.Equal(
            [EstadoTicket.Abierto, EstadoTicket.EnProgreso, EstadoTicket.Resuelto, EstadoTicket.Cerrado],
            Enum.GetValues<EstadoTicket>());
    }
}
