using HelpDeskWebIA.Entidades.Enums;

namespace HelpDeskWebIA.Negocio.Common;

public sealed record TicketDetalle(
    Ulid UrlId,
    string Asunto,
    string Descripcion,
    EstadoTicket Estado,
    DateTime FechaCreacion);
