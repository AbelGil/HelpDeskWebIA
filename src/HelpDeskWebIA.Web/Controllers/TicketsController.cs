using HelpDeskWebIA.Entidades;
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
    [Authorize(Roles = "Solicitante")]
    [HttpGet]
    public async Task<IActionResult> Index(int pagina = 1, CancellationToken cancellationToken = default)
    {
        Result<PaginaTickets> resultado = await ticketService.GetPaginaAsync(pagina, cancellationToken);
        if (!resultado.EsExito)
        {
            return Challenge();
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
    [Authorize(Roles = "Solicitante")]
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
            return resultado.Error == CodigosError.NoEncontrado ? NotFound() : Challenge();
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
}
