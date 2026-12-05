using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Enums;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Repositories;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace HelpDeskWebIA.Negocio.Services;

public sealed class TicketService(
    ITicketRepository ticketRepository,
    IUsuarioActual usuarioActual,
    ILogger<TicketService> logger) : ITicketService
{
    private const string RolAdministrador = "Administrador";
    private const string RolAgente = "Agente";
    private const string RolSolicitante = "Solicitante";
    private const int TamanoPagina = 10;
    private const int MaximoAsunto = 150;
    private const int MaximaDescripcion = 4000;

    public async Task<Result<TicketDetalle>> CreateAsync(
        string? asunto,
        string? descripcion,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetSolicitanteId(out int solicitanteId))
        {
            return Result<TicketDetalle>.Fallo(CodigosError.NoAutenticado, "Inicie sesión para crear un ticket.");
        }

        if (string.IsNullOrWhiteSpace(asunto) || asunto.Length > MaximoAsunto)
        {
            return Result<TicketDetalle>.Fallo(
                CodigosError.DatosInvalidos,
                "El asunto es obligatorio y no puede superar los 150 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(descripcion) || descripcion.Length > MaximaDescripcion)
        {
            return Result<TicketDetalle>.Fallo(
                CodigosError.DatosInvalidos,
                "La descripción es obligatoria y no puede superar los 4000 caracteres.");
        }

        Ticket ticket = new()
        {
            UrlId = Ulid.NewUlid(),
            Asunto = asunto,
            Descripcion = descripcion,
            SolicitanteId = solicitanteId
        };
        await ticketRepository.AddAsync(ticket, cancellationToken);
        logger.LogInformation("Ticket {UrlId} creado por {SolicitanteId}", ticket.UrlId, solicitanteId);

        return Result<TicketDetalle>.Exito(new TicketDetalle(
            ticket.UrlId,
            ticket.Asunto,
            ticket.Descripcion,
            ticket.Estado,
            ticket.FechaCreacion));
    }

    public async Task<Result<PaginaTickets>> GetPaginaAsync(
        int numeroPagina,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetSolicitanteId(out int solicitanteId))
        {
            return Result<PaginaTickets>.Fallo(CodigosError.NoAutenticado, "Inicie sesión para consultar los tickets.");
        }

        bool consultaGlobal = EsAdministrador() || usuarioActual.TieneRol(RolAgente);
        if (!consultaGlobal && !usuarioActual.TieneRol(RolSolicitante))
        {
            return Result<PaginaTickets>.Fallo(CodigosError.NoAutorizado, "No tienes permiso para consultar tickets.");
        }

        int? propietarioId = consultaGlobal ? null : solicitanteId;
        int paginaSolicitada = Math.Max(1, numeroPagina);
        PaginaTickets pagina = await GetPaginaDesdeRepositorioAsync(propietarioId, paginaSolicitada, cancellationToken);
        int ultimaPagina = Math.Max(1, (int)(((long)pagina.TotalRegistros + TamanoPagina - 1) / TamanoPagina));
        if (paginaSolicitada > ultimaPagina)
        {
            pagina = await GetPaginaDesdeRepositorioAsync(propietarioId, ultimaPagina, cancellationToken);
        }

        return Result<PaginaTickets>.Exito(pagina);
    }

    public async Task<Result> ChangeStatusAsync(
        Ulid urlId,
        EstadoTicket estado,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetSolicitanteId(out _))
        {
            return Result.Fallo(CodigosError.NoAutenticado, "Inicie sesión para cambiar el estado del ticket.");
        }

        if (!usuarioActual.TieneRol(RolAgente))
        {
            return Result.Fallo(CodigosError.NoAutorizado, "Solo un agente puede cambiar el estado del ticket.");
        }

        if (!Enum.IsDefined(estado))
        {
            return Result.Fallo(CodigosError.DatosInvalidos, "El estado seleccionado no es válido.");
        }

        bool actualizado = await ticketRepository.UpdateEstadoAsync(urlId, estado, cancellationToken);
        if (!actualizado)
        {
            return Result.Fallo(CodigosError.NoEncontrado, "No se encontró el ticket solicitado.");
        }

        logger.LogInformation("Ticket {UrlId} cambió al estado {Estado}", urlId, estado);
        return Result.Exito("El estado del ticket se actualizó correctamente.");
    }

    public async Task<Result<TicketDetalle>> GetDetalleAsync(
        Ulid urlId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetSolicitanteId(out int solicitanteId))
        {
            return Result<TicketDetalle>.Fallo(CodigosError.NoAutenticado, "Inicie sesión para consultar el ticket.");
        }

        bool consultaGlobal = EsAdministrador() || usuarioActual.TieneRol(RolAgente);
        if (!consultaGlobal && !usuarioActual.TieneRol(RolSolicitante))
        {
            return Result<TicketDetalle>.Fallo(CodigosError.NoAutorizado, "No tienes permiso para consultar tickets.");
        }

        TicketDetalle? ticket = consultaGlobal
            ? await ticketRepository.GetDetalleGlobalAsync(urlId, cancellationToken)
            : await ticketRepository.GetDetalleAsync(urlId, solicitanteId, cancellationToken);
        return ticket is null
            ? Result<TicketDetalle>.Fallo(CodigosError.NoEncontrado, "No se encontró el ticket solicitado.")
            : Result<TicketDetalle>.Exito(ticket);
    }

    private Task<PaginaTickets> GetPaginaDesdeRepositorioAsync(
        int? propietarioId,
        int numeroPagina,
        CancellationToken cancellationToken)
    {
        return propietarioId is int solicitanteId
            ? ticketRepository.GetPaginaAsync(solicitanteId, numeroPagina, TamanoPagina, cancellationToken)
            : ticketRepository.GetPaginaGlobalAsync(numeroPagina, TamanoPagina, cancellationToken);
    }

    private bool EsAdministrador()
    {
        return usuarioActual.TieneRol(RolAdministrador);
    }

    private bool TryGetSolicitanteId(out int solicitanteId)
    {
        solicitanteId = 0;
        if (!usuarioActual.EstaAutenticado || usuarioActual.UsuarioId is not int usuarioId)
        {
            return false;
        }

        solicitanteId = usuarioId;
        return true;
    }
}
