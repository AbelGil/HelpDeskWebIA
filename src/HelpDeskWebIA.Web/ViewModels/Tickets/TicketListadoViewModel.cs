using HelpDeskWebIA.Negocio.Common;

namespace HelpDeskWebIA.Web.ViewModels.Tickets;

public sealed class TicketListadoViewModel
{
    public int NumeroPagina { get; set; }

    public int TotalPaginas { get; set; }

    public IReadOnlyList<TicketListadoItem> Tickets { get; set; } = Array.Empty<TicketListadoItem>();
}
