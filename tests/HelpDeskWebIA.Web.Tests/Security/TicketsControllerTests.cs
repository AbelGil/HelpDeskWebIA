using System.Reflection;
using HelpDeskWebIA.Entidades.Enums;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Controllers;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;

namespace HelpDeskWebIA.Web.Tests.Security;

public sealed class TicketsControllerTests
{
    [Fact]
    public void Create_GetDevuelveViewModelVacio()
    {
        TicketsController controller = new(Substitute.For<ITicketService>());

        IActionResult resultado = controller.Create();

        CrearTicketViewModel modelo = Assert.IsType<CrearTicketViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal(string.Empty, modelo.Asunto);
        Assert.Equal(string.Empty, modelo.Descripcion);
    }

    [Fact]
    public async Task Create_PostModeloInvalidoNoInvocaServicio()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        TicketsController controller = new(ticketService);
        CrearTicketViewModel modelo = new() { Asunto = "Asunto", Descripcion = "Descripción" };
        controller.ModelState.AddModelError(nameof(modelo.Asunto), "El asunto es inválido.");

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        Assert.Same(modelo, Assert.IsType<ViewResult>(resultado).Model);
        await ticketService.DidNotReceive()
            .CreateAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_PostExitosoRedirigeAlDetallePorUrlId()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        Ulid urlId = Ulid.NewUlid();
        TicketDetalle ticket = new(urlId, "Asunto", "Descripción", EstadoTicket.Abierto, DateTime.UnixEpoch);
        ticketService.CreateAsync("Asunto", "Descripción", Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetalle>.Exito(ticket));
        TicketsController controller = new(ticketService);
        CrearTicketViewModel modelo = new() { Asunto = "Asunto", Descripcion = "Descripción" };

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redireccion.ActionName);
        Assert.Equal(urlId.ToString(), redireccion.RouteValues!["urlId"]);
    }

    [Fact]
    public async Task Create_PostErrorDeNegocioSeMuestraEnElFormulario()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.CreateAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetalle>.Fallo(CodigosError.DatosInvalidos, "El asunto no es válido."));
        TicketsController controller = new(ticketService);
        CrearTicketViewModel modelo = new() { Asunto = "Asunto", Descripcion = "Descripción" };

        IActionResult resultado = await controller.Create(modelo, TestContext.Current.CancellationToken);

        Assert.Same(modelo, Assert.IsType<ViewResult>(resultado).Model);
        Assert.Contains(
            controller.ModelState[string.Empty]!.Errors,
            error => error.ErrorMessage == "El asunto no es válido.");
    }

    [Fact]
    public async Task Index_DevuelvePaginaYRegistros()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        TicketListadoItem item = new(Ulid.NewUlid(), "Asunto", EstadoTicket.Abierto, DateTime.UnixEpoch);
        PaginaTickets pagina = new(2, 10, 11, [item]);
        ticketService.GetPaginaAsync(2, Arg.Any<CancellationToken>())
            .Returns(Result<PaginaTickets>.Exito(pagina));
        TicketsController controller = new(ticketService);

        IActionResult resultado = await controller.Index(2, TestContext.Current.CancellationToken);

        TicketListadoViewModel modelo = Assert.IsType<TicketListadoViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal(2, modelo.NumeroPagina);
        Assert.Equal(2, modelo.TotalPaginas);
        Assert.Collection(modelo.Tickets, ticket => Assert.Equal(item.UrlId, ticket.UrlId));
    }

    [Fact]
    public async Task Index_SinTicketsDevuelveUnaPaginaVacia()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.GetPaginaAsync(1, Arg.Any<CancellationToken>())
            .Returns(Result<PaginaTickets>.Exito(new PaginaTickets(1, 10, 0, [])));
        TicketsController controller = new(ticketService);

        IActionResult resultado = await controller.Index(1, TestContext.Current.CancellationToken);

        TicketListadoViewModel modelo = Assert.IsType<TicketListadoViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Empty(modelo.Tickets);
        Assert.Equal(1, modelo.TotalPaginas);
    }

    [Fact]
    public async Task ChangeStatus_PostExitosoRedirigeAlDetalle()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.ChangeStatusAsync(Arg.Any<Ulid>(), EstadoTicket.Resuelto, Arg.Any<CancellationToken>())
            .Returns(Result.Exito("Estado actualizado."));
        TicketsController controller = CreateController(ticketService);
        Ulid urlId = Ulid.NewUlid();
        CambiarEstadoTicketViewModel modelo = new() { UrlId = urlId.ToString(), Estado = EstadoTicket.Resuelto };

        IActionResult resultado = await controller.ChangeStatus(modelo, TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redireccion.ActionName);
        Assert.Equal(urlId.ToString(), redireccion.RouteValues!["urlId"]);
        await ticketService.Received(1).ChangeStatusAsync(urlId, EstadoTicket.Resuelto, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatus_PostEstadoInvalidoNoInvocaServicio()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        TicketsController controller = CreateController(ticketService);
        CambiarEstadoTicketViewModel modelo = new()
        {
            UrlId = Ulid.NewUlid().ToString(),
            Estado = (EstadoTicket)99
        };
        controller.ModelState.AddModelError(nameof(modelo.Estado), "Estado inválido.");

        IActionResult resultado = await controller.ChangeStatus(modelo, TestContext.Current.CancellationToken);

        RedirectToActionResult redireccion = Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Equal(nameof(TicketsController.Details), redireccion.ActionName);
        await ticketService.DidNotReceive()
            .ChangeStatusAsync(Arg.Any<Ulid>(), Arg.Any<EstadoTicket>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatus_PostTicketInexistenteDevuelveNoEncontrado()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        ticketService.ChangeStatusAsync(Arg.Any<Ulid>(), Arg.Any<EstadoTicket>(), Arg.Any<CancellationToken>())
            .Returns(Result.Fallo(CodigosError.NoEncontrado, "No se encontró el ticket solicitado."));
        TicketsController controller = CreateController(ticketService);
        CambiarEstadoTicketViewModel modelo = new()
        {
            UrlId = Ulid.NewUlid().ToString(),
            Estado = EstadoTicket.Cerrado
        };

        IActionResult resultado = await controller.ChangeStatus(modelo, TestContext.Current.CancellationToken);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Details_UrlIdMalformadoDevuelveNoEncontradoSinInvocarServicio()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        TicketsController controller = new(ticketService);

        IActionResult resultado = await controller.Details("no-es-un-ulid", TestContext.Current.CancellationToken);

        Assert.IsType<NotFoundResult>(resultado);
        await ticketService.DidNotReceive().GetDetalleAsync(Arg.Any<Ulid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Details_TicketNoEncontradoDevuelveNoEncontrado()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        Ulid urlId = Ulid.NewUlid();
        ticketService.GetDetalleAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetalle>.Fallo(CodigosError.NoEncontrado, "No se encontró el ticket solicitado."));
        TicketsController controller = new(ticketService);

        IActionResult resultado = await controller.Details(urlId.ToString(), TestContext.Current.CancellationToken);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    public async Task Details_PropioDevuelveViewModelSinIdInterno()
    {
        ITicketService ticketService = Substitute.For<ITicketService>();
        Ulid urlId = Ulid.NewUlid();
        TicketDetalle ticket = new(urlId, "Asunto", "Descripción", EstadoTicket.Resuelto, DateTime.UnixEpoch);
        ticketService.GetDetalleAsync(urlId, Arg.Any<CancellationToken>())
            .Returns(Result<TicketDetalle>.Exito(ticket));
        TicketsController controller = new(ticketService);

        IActionResult resultado = await controller.Details(urlId.ToString(), TestContext.Current.CancellationToken);

        TicketDetalleViewModel modelo = Assert.IsType<TicketDetalleViewModel>(Assert.IsType<ViewResult>(resultado).Model);
        Assert.Equal(urlId.ToString(), modelo.UrlId);
        Assert.Equal("Asunto", modelo.Asunto);
        Assert.Equal("Descripción", modelo.Descripcion);
        Assert.Equal(EstadoTicket.Resuelto, modelo.Estado);
        Assert.Null(typeof(TicketDetalleViewModel).GetProperty("Id"));
    }

    private static TicketsController CreateController(ITicketService ticketService)
    {
        TicketsController controller = new(ticketService)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Substitute.For<ITempDataProvider>())
        };
        return controller;
    }

    [Fact]
    public void Acciones_ExigenPermisoYRolSolicitanteYPostAntifalsificacion()
    {
        MethodInfo[] acciones =
        [
            typeof(TicketsController).GetMethod(nameof(TicketsController.Create), Type.EmptyTypes)!,
            typeof(TicketsController).GetMethod(nameof(TicketsController.Create), [typeof(CrearTicketViewModel), typeof(CancellationToken)])!,
            typeof(TicketsController).GetMethod(nameof(TicketsController.Index))!,
            typeof(TicketsController).GetMethod(nameof(TicketsController.Details))!,
            typeof(TicketsController).GetMethod(nameof(TicketsController.ChangeStatus))!
        ];
        string[] rolesEsperados = ["Solicitante", "Solicitante", "Solicitante,Agente,Administrador", "Solicitante,Agente,Administrador", "Agente"];

        for (int indice = 0; indice < acciones.Length; indice++)
        {
            MethodInfo accion = acciones[indice];
            TienePermisoAttribute? permiso = accion.GetCustomAttribute<TienePermisoAttribute>();
            AuthorizeAttribute autorizacion = accion.GetCustomAttributes<AuthorizeAttribute>()
                .Single(atributo => atributo.Roles is not null);
            Assert.NotNull(permiso);
            Assert.Equal($"{TienePermisoAttribute.PrefijoPolitica}{Permisos.Tickets.Acceder}", permiso.Policy);
            Assert.Equal(rolesEsperados[indice], autorizacion.Roles);
        }

        MethodInfo crearPost = acciones[1];
        MethodInfo cambiarEstadoPost = acciones[4];
        Assert.NotNull(crearPost.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(crearPost.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
        Assert.NotNull(cambiarEstadoPost.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(cambiarEstadoPost.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }
}
