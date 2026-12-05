using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Enums;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskWebIA.Web.Controllers;

public sealed class TicketsController(ITicketService ticketService) : Controller
{
    [TienePermiso(Permisos.Tickets.Acceder)]
    [Authorize(Roles = "Solicitante")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CrearTicketViewModel());
    }

    [TienePermiso(Permisos.Tickets.Acceder)]
    [Authorize(Roles = "Solicitante")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CrearTicketViewModel modelo,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        Result<TicketDetalle> resultado = await ticketService.CreateAsync(
            modelo.Asunto,
            modelo.Descripcion,
            cancellationToken);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(modelo);
        }

        TicketDetalle ticket = resultado.Valor!;
        return RedirectToAction(nameof(Details), new { urlId = ticket.UrlId.ToString() });
    }

    [TienePermiso(Permisos.Tickets.Acceder)]
    [Authorize(Roles = "Solicitante,Agente,Administrador")]
    [HttpGet]
    public async Task<IActionResult> Index(int pagina = 1, CancellationToken cancellationToken = default)
    {
        Result<PaginaTickets> resultado = await ticketService.GetPaginaAsync(pagina, cancellationToken);
        if (!resultado.EsExito)
        {
            return resultado.Error == CodigosError.NoAutorizado ? Forbid() : Challenge();
        }

        PaginaTickets paginaTickets = resultado.Valor!;
        int totalPaginas = Math.Max(1, (int)(((long)paginaTickets.TotalRegistros + paginaTickets.TamanoPagina - 1)
            / paginaTickets.TamanoPagina));
        TicketListadoViewModel modelo = new()
        {
            NumeroPagina = paginaTickets.NumeroPagina,
            TotalPaginas = totalPaginas,
            Tickets = paginaTickets.Tickets
        };
        return View(modelo);
    }

    [TienePermiso(Permisos.Tickets.Acceder)]
    [Authorize(Roles = "Agente")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(
        CambiarEstadoTicketViewModel modelo,
        CancellationToken cancellationToken)
    {
        if (!Ulid.TryParse(modelo.UrlId, out Ulid urlId))
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Selecciona un estado válido.";
            return RedirectToAction(nameof(Details), new { urlId = modelo.UrlId });
        }

        Result resultado = await ticketService.ChangeStatusAsync(
            urlId,
            modelo.Estado!.Value,
            cancellationToken);
        if (!resultado.EsExito)
        {
            return resultado.Error switch
            {
                CodigosError.NoEncontrado => NotFound(),
                CodigosError.NoAutorizado => Forbid(),
                CodigosError.DatosInvalidos => RedirectWithError(modelo.UrlId, resultado.Mensaje),
                _ => Challenge()
            };
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Details), new { urlId = modelo.UrlId });
    }

    [TienePermiso(Permisos.Tickets.Acceder)]
    [Authorize(Roles = "Solicitante,Agente,Administrador")]
    [HttpGet]
    public async Task<IActionResult> Details(string? urlId, CancellationToken cancellationToken)
    {
        if (!Ulid.TryParse(urlId, out Ulid parsedUrlId))
        {
            return NotFound();
        }

        Result<TicketDetalle> resultado = await ticketService.GetDetalleAsync(parsedUrlId, cancellationToken);
        if (!resultado.EsExito)
        {
            return resultado.Error switch
            {
                CodigosError.NoEncontrado => NotFound(),
                CodigosError.NoAutorizado => Forbid(),
                _ => Challenge()
            };
        }

        TicketDetalle ticket = resultado.Valor!;
        return View(new TicketDetalleViewModel
        {
            UrlId = ticket.UrlId.ToString(),
            Asunto = ticket.Asunto,
            Descripcion = ticket.Descripcion,
            Estado = ticket.Estado,
            FechaCreacion = ticket.FechaCreacion
        });
    }

    private IActionResult RedirectWithError(string urlId, string mensaje)
    {
        TempData["Error"] = mensaje;
        return RedirectToAction(nameof(Details), new { urlId });
    }
}
