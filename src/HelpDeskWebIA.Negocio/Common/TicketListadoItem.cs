using HelpDeskWebIA.Entidades.Enums;

namespace HelpDeskWebIA.Negocio.Common;

public sealed record TicketListadoItem(
    Ulid UrlId,
    string Asunto,
    EstadoTicket Estado,
    DateTime FechaCreacion);
