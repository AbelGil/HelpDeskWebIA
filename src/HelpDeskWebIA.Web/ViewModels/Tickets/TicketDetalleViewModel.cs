using HelpDeskWebIA.Entidades.Enums;

namespace HelpDeskWebIA.Web.ViewModels.Tickets;

public sealed class TicketDetalleViewModel
{
    public string UrlId { get; set; } = string.Empty;

    public string Asunto { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public EstadoTicket Estado { get; set; }

    public DateTime FechaCreacion { get; set; }
}
