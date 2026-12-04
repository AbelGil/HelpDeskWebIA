using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Common;

namespace HelpDeskWebIA.Negocio.Interfaces.Repositories;

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<PaginaTickets> GetPaginaAsync(
        int solicitanteId,
        int numeroPagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);

    Task<TicketDetalle?> GetDetalleAsync(
        Ulid urlId,
        int solicitanteId,
        CancellationToken cancellationToken = default);
}
