using HelpDeskWebIA.Entidades.Enums;
using HelpDeskWebIA.Negocio.Common;

namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface ITicketService
{
    Task<Result<TicketDetalle>> CreateAsync(
        string? asunto,
        string? descripcion,
        CancellationToken cancellationToken = default);

    Task<Result<PaginaTickets>> GetPaginaAsync(
        int numeroPagina,
        CancellationToken cancellationToken = default);

    Task<Result<TicketDetalle>> GetDetalleAsync(
        Ulid urlId,
        CancellationToken cancellationToken = default);

    Task<Result> ChangeStatusAsync(
        Ulid urlId,
        EstadoTicket estado,
        CancellationToken cancellationToken = default);
}
