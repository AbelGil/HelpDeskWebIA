using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Enums;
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

    Task<PaginaTickets> GetPaginaGlobalAsync(
        int numeroPagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);

    Task<TicketDetalle?> GetDetalleAsync(
        Ulid urlId,
        int solicitanteId,
        CancellationToken cancellationToken = default);

    Task<TicketDetalle?> GetDetalleGlobalAsync(
        Ulid urlId,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateEstadoAsync(
        Ulid urlId,
        EstadoTicket estado,
        CancellationToken cancellationToken = default);
}
