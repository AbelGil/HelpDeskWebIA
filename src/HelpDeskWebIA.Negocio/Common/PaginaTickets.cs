namespace HelpDeskWebIA.Negocio.Common;

public sealed record PaginaTickets(
    int NumeroPagina,
    int TamanoPagina,
    int TotalRegistros,
    IReadOnlyList<TicketListadoItem> Tickets);
