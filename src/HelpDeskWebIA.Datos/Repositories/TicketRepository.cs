using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskWebIA.Datos.Repositories;

public sealed class TicketRepository(HelpDeskWebIADbContext contexto) : ITicketRepository
{
    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await contexto.Tickets.AddAsync(ticket, cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task<PaginaTickets> GetPaginaAsync(
        int solicitanteId,
        int numeroPagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = contexto.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.SolicitanteId == solicitanteId);

        int totalRegistros = await consulta.CountAsync(cancellationToken);
        IReadOnlyList<TicketListadoItem> tickets = await consulta
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .ThenByDescending(ticket => ticket.Id)
            .Skip((int)Math.Clamp(((long)numeroPagina - 1) * tamanoPagina, 0, int.MaxValue))
            .Take(tamanoPagina)
            .Select(ticket => new TicketListadoItem(
                ticket.UrlId,
                ticket.Asunto,
                ticket.Estado,
                ticket.FechaCreacion))
            .ToListAsync(cancellationToken);

        return new PaginaTickets(numeroPagina, tamanoPagina, totalRegistros, tickets);
    }

    public async Task<TicketDetalle?> GetDetalleAsync(
        Ulid urlId,
        int solicitanteId,
        CancellationToken cancellationToken = default)
    {
        return await contexto.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.UrlId == urlId && ticket.SolicitanteId == solicitanteId)
            .Select(ticket => new TicketDetalle(
                ticket.UrlId,
                ticket.Asunto,
                ticket.Descripcion,
                ticket.Estado,
                ticket.FechaCreacion))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
