using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Enums;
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

    public Task<PaginaTickets> GetPaginaAsync(
        int solicitanteId,
        int numeroPagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = contexto.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.SolicitanteId == solicitanteId);
        return GetPaginaAsync(consulta, numeroPagina, tamanoPagina, cancellationToken);
    }

    public Task<PaginaTickets> GetPaginaGlobalAsync(
        int numeroPagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default)
    {
        return GetPaginaAsync(contexto.Tickets.AsNoTracking(), numeroPagina, tamanoPagina, cancellationToken);
    }

    public Task<TicketDetalle?> GetDetalleAsync(
        Ulid urlId,
        int solicitanteId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = contexto.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.UrlId == urlId && ticket.SolicitanteId == solicitanteId);
        return GetDetalleAsync(consulta, cancellationToken);
    }

    public Task<TicketDetalle?> GetDetalleGlobalAsync(
        Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = contexto.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.UrlId == urlId);
        return GetDetalleAsync(consulta, cancellationToken);
    }

    private static async Task<TicketDetalle?> GetDetalleAsync(
        IQueryable<Ticket> consulta,
        CancellationToken cancellationToken)
    {
        return await consulta
            .Select(ticket => new TicketDetalle(
                ticket.UrlId,
                ticket.Asunto,
                ticket.Descripcion,
                ticket.Estado,
                ticket.FechaCreacion))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateEstadoAsync(
        Ulid urlId,
        EstadoTicket estado,
        CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await contexto.Tickets.SingleOrDefaultAsync(
            registro => registro.UrlId == urlId,
            cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        ticket.Estado = estado;
        await contexto.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static async Task<PaginaTickets> GetPaginaAsync(
        IQueryable<Ticket> consulta,
        int numeroPagina,
        int tamanoPagina,
        CancellationToken cancellationToken)
    {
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
}
